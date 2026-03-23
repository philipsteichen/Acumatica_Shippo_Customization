using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PX.Data;
using PX.Data.BQL.Fluent;
using PX.Objects.SO;

namespace ShippoAcumatica
{
    public class SOShipmentEntry_ShippoExt : PXGraphExtension<SOShipmentEntry>
    {
        public static bool IsActive() => true;

        #region Views

        public SelectFrom<SPSetup>.View ShippoSetup;

        #endregion

        #region Actions

        public PXAction<SOShipment> GetRates;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Get Rates", MapEnableRights = PXCacheRights.Update)]
        protected virtual IEnumerable getRates(PXAdapter adapter)
        {
            SOShipment shipment = Base.Document.Current;
            if (shipment == null) return adapter.Get();

            SPSetup setup = ShippoSetup.SelectSingle();
            if (string.IsNullOrEmpty(setup?.ApiToken))
            {
                throw new PXException("Shippo API Token is not configured. Please set it in Shippo Preferences.");
            }

            ShippoApiClient client = null;
            try
            {
                client = new ShippoApiClient(setup.ApiToken, setup.TestMode == true);
                var shippoExt = shipment.GetExtension<SOShipmentExt>();

                // Build address and parcel from shipment data, then request rates
                var shippoShipment = client.CreateShipment(Base, shipment, setup);

                if (shippoShipment != null)
                {
                    shippoExt.UsrSPShippoShipmentID = shippoShipment.ObjectId;
                    Base.Document.Update(shipment);

                    // Build rate list from API response
                    var rateList = new List<ShippoRate>();
                    int seq = 0;
                    foreach (var rate in shippoShipment.Rates)
                    {
                        rateList.Add(new ShippoRate
                        {
                            LineNbr = ++seq,
                            RateObjectID = rate.ObjectId,
                            Carrier = rate.Provider,
                            CarrierAccount = rate.CarrierAccount,
                            Service = rate.ServiceLevel?.Token,
                            ServiceName = rate.ServiceLevel?.Name,
                            Amount = rate.Amount,
                            Currency = rate.Currency,
                            TransitDays = rate.EstimatedDays,
                            Selected = false
                        });
                    }

                    var preferredRate = ResolvePreferredRate(shipment, setup, rateList);
                    if (preferredRate != null)
                    {
                        preferredRate.Selected = true;
                    }

                    PersistRates(shipment.ShipmentNbr, rateList);

                    ShippoLogHelper.Log(Base, "GetRates", shipment.ShipmentNbr,
                        client.LastRequestUrl, client.LastRequestBody, client.LastResponseCode, client.LastResponseBody,
                        $"Retrieved {rateList.Count} rates");
                }
            }
            catch (Exception ex)
            {
                ShippoLogHelper.Log(Base, "GetRates", shipment.ShipmentNbr,
                    client?.LastRequestUrl ?? "POST /shipments/",
                    client?.LastRequestBody,
                    client?.LastResponseCode ?? 0,
                    client?.LastResponseBody,
                    ex.Message);
                throw new PXException($"Shippo API error: {ex.Message}");
            }

            string popupUrl = string.Format("{0}/Main?ScreenId=GX501000&ShipmentNbr={1}&PopupPanel=On",
                HttpContext.Current?.Request?.ApplicationPath?.TrimEnd('/') ?? string.Empty,
                Uri.EscapeDataString(shipment.ShipmentNbr));

            throw new PXRedirectToUrlException(popupUrl, PXBaseRedirectException.WindowMode.NewWindow, "Select Shippo Rate");
        }

        public PXAction<SOShipment> BuyLabel;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Buy Label", MapEnableRights = PXCacheRights.Update)]
        protected virtual IEnumerable buyLabel(PXAdapter adapter)
        {
            SOShipment shipment = Base.Document.Current;
            if (shipment == null) return adapter.Get();

            SPSetup setup = ShippoSetup.SelectSingle();
            if (string.IsNullOrEmpty(setup?.ApiToken))
            {
                throw new PXException("Shippo API Token is not configured.");
            }

            var shippoExt = shipment.GetExtension<SOShipmentExt>();

            // Find the selected rate
            ShippoRate selectedRate = GetSelectedRate(shipment, setup);

            if (selectedRate == null)
            {
                throw new PXException("Please select a rate before purchasing a label.");
            }

            // Confirm purchase with the user
            string confirmMsg = string.Format(
                "Purchase label?\n\nCarrier: {0}\nService: {1}\nCost: {2:C2} {3}\nEst. Transit: {4} day(s)",
                selectedRate.Carrier ?? "N/A",
                selectedRate.ServiceName ?? selectedRate.Service ?? "N/A",
                selectedRate.Amount ?? 0m,
                selectedRate.Currency ?? "USD",
                selectedRate.TransitDays?.ToString() ?? "N/A");

            if (Base.Document.Ask("Confirm Label Purchase", confirmMsg, MessageButtons.YesNo) != WebDialogResult.Yes)
            {
                return adapter.Get();
            }

            ShippoApiClient client = null;
            try
            {
                client = new ShippoApiClient(setup.ApiToken, setup.TestMode == true);
                var transaction = client.PurchaseLabel(selectedRate.RateObjectID, setup.LabelFormat);

                if (transaction != null)
                {
                    // For multi-parcel shipments, fetch all per-parcel transactions
                    var allTransactions = client.GetTransactionsByRate(selectedRate.RateObjectID);
                    if (allTransactions == null || allTransactions.Count == 0)
                    {
                        allTransactions = new List<ShippoTransactionResult> { transaction };
                    }

                    var trackingNumbers = new List<string>();
                    var labelUrls = new List<string>();
                    foreach (var txn in allTransactions)
                    {
                        if (!string.IsNullOrWhiteSpace(txn.TrackingNumber))
                            trackingNumbers.Add(txn.TrackingNumber);
                        if (!string.IsNullOrWhiteSpace(txn.LabelUrl))
                            labelUrls.Add(txn.LabelUrl);
                    }

                    shippoExt.UsrSPShippoTransactionID = transaction.ObjectId;
                    shippoExt.UsrSPCarrier = selectedRate.Carrier;
                    shippoExt.UsrSPService = selectedRate.ServiceName;
                    shippoExt.UsrSPTrackingNumber = string.Join(", ", trackingNumbers);
                    shippoExt.UsrSPShippingCost = selectedRate.Amount;
                    shippoExt.UsrSPLabelURL = transaction.LabelUrl;
                    shippoExt.UsrSPLabelCreateDate = DateTime.UtcNow;
                    shippoExt.UsrSPTrackingStatus = transaction.TrackingStatus?.ToString();
                    shippoExt.UsrSPRateObjectID = selectedRate.RateObjectID;

                    // Write tracking numbers to SOPackageDetailEx
                    int pkgIdx = 0;
                    foreach (SOPackageDetailEx pkg in Base.Packages.Select())
                    {
                        if (pkgIdx < allTransactions.Count && !string.IsNullOrWhiteSpace(allTransactions[pkgIdx].TrackingNumber))
                        {
                            pkg.TrackNumber = allTransactions[pkgIdx].TrackingNumber;
                            Base.Packages.Update(pkg);
                        }
                        pkgIdx++;
                    }

                    Base.Document.Update(shipment);
                    Base.Actions.PressSave();

                    // Persist per-parcel labels
                    PersistLabels(shipment.ShipmentNbr, allTransactions);

                    ShippoLogHelper.Log(Base, "BuyLabel", shipment.ShipmentNbr,
                        client.LastRequestUrl, client.LastRequestBody, client.LastResponseCode, client.LastResponseBody,
                        $"Label purchased: {string.Join(", ", trackingNumbers)} ({allTransactions.Count} parcel(s))");
                }
            }
            catch (Exception ex)
            {
                ShippoLogHelper.Log(Base, "BuyLabel", shipment.ShipmentNbr,
                    client?.LastRequestUrl ?? "POST /transactions/",
                    client?.LastRequestBody,
                    client?.LastResponseCode ?? 0,
                    client?.LastResponseBody,
                    ex.Message);
                throw new PXException($"Shippo API error: {ex.Message}");
            }

            return adapter.Get();
        }

        public PXAction<SOShipment> PrintLabel;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Print Label", MapEnableRights = PXCacheRights.Select)]
        protected virtual IEnumerable printLabel(PXAdapter adapter)
        {
            SOShipment shipment = Base.Document.Current;
            if (shipment == null) return adapter.Get();

            var shippoExt = shipment.GetExtension<SOShipmentExt>();
            if (string.IsNullOrEmpty(shippoExt?.UsrSPLabelURL))
            {
                throw new PXException("No label URL available. Please purchase a label first.");
            }

            // Check if there are multiple labels (multi-parcel)
            int labelCount = PXSelect<SPShipmentLabel,
                Where<SPShipmentLabel.shipmentNbr, Equal<Required<SPShipmentLabel.shipmentNbr>>>>
                .Select(Base, shipment.ShipmentNbr).Count;

            if (labelCount > 1)
            {
                // Redirect to the labels page showing all per-parcel labels
                string labelsUrl = string.Format("{0}/Main?ScreenId=GX502000&ShipmentNbr={1}",
                    HttpContext.Current?.Request?.ApplicationPath?.TrimEnd('/') ?? string.Empty,
                    Uri.EscapeDataString(shipment.ShipmentNbr));
                throw new PXRedirectToUrlException(labelsUrl, PXBaseRedirectException.WindowMode.NewWindow, "View Labels");
            }

            throw new PXRedirectToUrlException(shippoExt.UsrSPLabelURL, PXBaseRedirectException.WindowMode.New, "Open Label");
        }

        public PXAction<SOShipment> VoidLabel;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Void Label", MapEnableRights = PXCacheRights.Update)]
        protected virtual IEnumerable voidLabel(PXAdapter adapter)
        {
            SOShipment shipment = Base.Document.Current;
            if (shipment == null) return adapter.Get();

            SPSetup setup = ShippoSetup.SelectSingle();
            if (string.IsNullOrEmpty(setup?.ApiToken))
            {
                throw new PXException("Shippo API Token is not configured.");
            }

            var shippoExt = shipment.GetExtension<SOShipmentExt>();

            if (string.IsNullOrEmpty(shippoExt?.UsrSPShippoTransactionID))
            {
                throw new PXException("No label to void.");
            }

            // Confirm void with the user
            string voidMsg = string.Format(
                "Void this label?\n\nCarrier: {0}\nService: {1}\nTracking: {2}\nCost: {3:C2}",
                shippoExt.UsrSPCarrier ?? "N/A",
                shippoExt.UsrSPService ?? "N/A",
                shippoExt.UsrSPTrackingNumber ?? "N/A",
                shippoExt.UsrSPShippingCost ?? 0m);

            if (Base.Document.Ask("Confirm Void Label", voidMsg, MessageButtons.YesNo) != WebDialogResult.Yes)
            {
                return adapter.Get();
            }

            ShippoApiClient client = null;
            try
            {
                client = new ShippoApiClient(setup.ApiToken, setup.TestMode == true);
                client.VoidLabel(shippoExt.UsrSPShippoTransactionID);

                // Clear the label fields
                shippoExt.UsrSPShippoTransactionID = null;
                shippoExt.UsrSPCarrier = null;
                shippoExt.UsrSPService = null;
                shippoExt.UsrSPTrackingNumber = null;
                shippoExt.UsrSPShippingCost = null;
                shippoExt.UsrSPLabelURL = null;
                shippoExt.UsrSPLabelCreateDate = null;
                shippoExt.UsrSPTrackingStatus = null;
                shippoExt.UsrSPRateObjectID = null;

                Base.Document.Update(shipment);
                Base.Actions.PressSave();

                ClearLabels(shipment.ShipmentNbr);

                ShippoLogHelper.Log(Base, "VoidLabel", shipment.ShipmentNbr,
                    client.LastRequestUrl, client.LastRequestBody, client.LastResponseCode, client.LastResponseBody, "Label voided successfully.");
            }
            catch (Exception ex)
            {
                ShippoLogHelper.Log(Base, "VoidLabel", shipment.ShipmentNbr,
                    client?.LastRequestUrl ?? "POST /refunds/",
                    client?.LastRequestBody,
                    client?.LastResponseCode ?? 0,
                    client?.LastResponseBody,
                    ex.Message);
                throw new PXException($"Shippo API error: {ex.Message}");
            }

            return adapter.Get();
        }

        public PXAction<SOShipment> RefreshTracking;

        [PXButton(CommitChanges = true)]
        [PXUIField(DisplayName = "Refresh Tracking", MapEnableRights = PXCacheRights.Select)]
        protected virtual IEnumerable refreshTracking(PXAdapter adapter)
        {
            SOShipment shipment = Base.Document.Current;
            if (shipment == null) return adapter.Get();

            SPSetup setup = ShippoSetup.SelectSingle();
            if (string.IsNullOrEmpty(setup?.ApiToken))
            {
                throw new PXException("Shippo API Token is not configured.");
            }

            var shippoExt = shipment.GetExtension<SOShipmentExt>();

            if (string.IsNullOrEmpty(shippoExt?.UsrSPTrackingNumber))
            {
                throw new PXException("No tracking information available.");
            }

            ShippoApiClient client = null;
            try
            {
                client = new ShippoApiClient(setup.ApiToken, setup.TestMode == true);
                var trackingCarrier = ResolveTrackingCarrier(shipment, shippoExt);
                var tracking = client.GetTracking(trackingCarrier, shippoExt.UsrSPTrackingNumber);

                if (tracking != null)
                {
                    shippoExt.UsrSPTrackingStatus = tracking.TrackingStatus?.Status;
                    Base.Document.Update(shipment);
                    Base.Actions.PressSave();

                    ShippoLogHelper.Log(Base, "RefreshTracking", shipment.ShipmentNbr,
                        client.LastRequestUrl,
                        client.LastRequestBody, client.LastResponseCode, client.LastResponseBody,
                        $"Status: {tracking.TrackingStatus?.Status}");
                }
            }
            catch (Exception ex)
            {
                ShippoLogHelper.Log(Base, "RefreshTracking", shipment.ShipmentNbr,
                    client?.LastRequestUrl ?? "GET /tracks/",
                    client?.LastRequestBody,
                    client?.LastResponseCode ?? 0,
                    client?.LastResponseBody,
                    ex.Message);
                throw new PXException($"Shippo API error: {ex.Message}");
            }

            return adapter.Get();
        }

        #endregion

        private ShippoRate GetSelectedRate(SOShipment shipment, SPSetup setup)
        {
            var persistedRate = GetPersistedSelectedRate(shipment?.ShipmentNbr);
            if (persistedRate != null)
            {
                return persistedRate;
            }

            throw new PXException("No rate selected. Please click Get Rates and select a rate first.");
        }

        private ShippoRate ResolvePreferredRate(SOShipment shipment, SPSetup setup, List<ShippoRate> allRates)
        {
            if (allRates == null || allRates.Count == 0)
            {
                return null;
            }

            var mapping = PXSelect<SPCarrierMapping,
                Where<SPCarrierMapping.shipVia, Equal<Required<SPCarrierMapping.shipVia>>,
                    And<SPCarrierMapping.active, Equal<True>>>>
                .Select(Base, shipment?.ShipVia)
                .TopFirst;

            string preferredCarrierAccount = mapping?.ShippoCarrierAccount;
            string preferredServiceToken = mapping?.ShippoServiceToken;

            if (string.IsNullOrWhiteSpace(preferredCarrierAccount))
            {
                preferredCarrierAccount = setup?.DefaultCarrierAccount;
            }

            var rateResult = allRates.FirstOrDefault(rate =>
                (string.IsNullOrWhiteSpace(preferredServiceToken) ||
                 string.Equals(rate.Service, preferredServiceToken, StringComparison.OrdinalIgnoreCase)) &&
                (string.IsNullOrWhiteSpace(preferredCarrierAccount) ||
                 string.Equals(rate.CarrierAccount, preferredCarrierAccount, StringComparison.OrdinalIgnoreCase)));

            if (rateResult != null)
            {
                return rateResult;
            }

            if (!string.IsNullOrWhiteSpace(preferredServiceToken))
            {
                rateResult = allRates.FirstOrDefault(rate =>
                    string.Equals(rate.Service, preferredServiceToken, StringComparison.OrdinalIgnoreCase));
            }

            return rateResult;
        }

        private ShippoRate GetPersistedSelectedRate(string shipmentNbr)
        {
            if (string.IsNullOrEmpty(shipmentNbr))
            {
                return null;
            }

            SPShipmentRate persistedRate = PXSelect<
                SPShipmentRate,
                Where<
                    SPShipmentRate.shipmentNbr, Equal<Required<SPShipmentRate.shipmentNbr>>,
                    And<SPShipmentRate.selected, Equal<True>>>>
                .Select(Base, shipmentNbr);

            if (persistedRate == null)
            {
                return null;
            }

            return new ShippoRate
            {
                LineNbr = persistedRate.LineNbr,
                Selected = persistedRate.Selected,
                RateObjectID = persistedRate.RateObjectID,
                Carrier = persistedRate.Carrier,
                CarrierAccount = persistedRate.CarrierAccount,
                Service = persistedRate.Service,
                ServiceName = persistedRate.ServiceName,
                Amount = persistedRate.Amount,
                Currency = persistedRate.Currency,
                TransitDays = persistedRate.TransitDays
            };
        }

        private void PersistRates(string shipmentNbr, IEnumerable<ShippoRate> rates)
        {
            if (string.IsNullOrEmpty(shipmentNbr))
            {
                return;
            }

            var rateGraph = PXGraph.CreateInstance<ShippoRateSelectMaint>();
            foreach (SPShipmentRate existingRate in PXSelect<
                SPShipmentRate,
                Where<SPShipmentRate.shipmentNbr, Equal<Required<SPShipmentRate.shipmentNbr>>>>
                .Select(rateGraph, shipmentNbr))
            {
                rateGraph.AllRates.Delete(existingRate);
            }

            foreach (ShippoRate rate in rates)
            {
                rateGraph.AllRates.Insert(new SPShipmentRate
                {
                    ShipmentNbr = shipmentNbr,
                    LineNbr = rate.LineNbr,
                    Selected = rate.Selected == true,
                    RateObjectID = rate.RateObjectID,
                    Carrier = rate.Carrier,
                    CarrierAccount = rate.CarrierAccount,
                    Service = rate.Service,
                    ServiceName = rate.ServiceName,
                    Amount = rate.Amount,
                    Currency = rate.Currency,
                    TransitDays = rate.TransitDays
                });
            }

            rateGraph.Actions.PressSave();
        }

        private void PersistLabels(string shipmentNbr, List<ShippoTransactionResult> transactions)
        {
            if (string.IsNullOrEmpty(shipmentNbr) || transactions == null) return;

            var labelGraph = PXGraph.CreateInstance<ShippoLabelMaint>();

            // Clear existing labels
            foreach (SPShipmentLabel existing in PXSelect<SPShipmentLabel,
                Where<SPShipmentLabel.shipmentNbr, Equal<Required<SPShipmentLabel.shipmentNbr>>>>
                .Select(labelGraph, shipmentNbr))
            {
                labelGraph.Labels.Delete(existing);
            }

            // Insert new labels
            int seq = 0;
            foreach (var txn in transactions)
            {
                if (string.IsNullOrWhiteSpace(txn.LabelUrl)) continue;
                labelGraph.Labels.Insert(new SPShipmentLabel
                {
                    ShipmentNbr = shipmentNbr,
                    LineNbr = ++seq,
                    TransactionID = txn.ObjectId,
                    TrackingNumber = txn.TrackingNumber,
                    LabelURL = txn.LabelUrl
                });
            }

            labelGraph.Actions.PressSave();
        }

        private void ClearLabels(string shipmentNbr)
        {
            if (string.IsNullOrEmpty(shipmentNbr)) return;

            var labelGraph = PXGraph.CreateInstance<ShippoLabelMaint>();
            foreach (SPShipmentLabel existing in PXSelect<SPShipmentLabel,
                Where<SPShipmentLabel.shipmentNbr, Equal<Required<SPShipmentLabel.shipmentNbr>>>>
                .Select(labelGraph, shipmentNbr))
            {
                labelGraph.Labels.Delete(existing);
            }
            labelGraph.Actions.PressSave();
        }

        private string ResolveTrackingCarrier(SOShipment shipment, SOShipmentExt shippoExt)
        {
            string carrier = shippoExt?.UsrSPCarrier;
            if (string.IsNullOrWhiteSpace(carrier) && !string.IsNullOrWhiteSpace(shipment?.ShipVia))
            {
                carrier = shipment.ShipVia;
            }

            if (string.IsNullOrWhiteSpace(carrier))
            {
                throw new PXException("No carrier information is available for tracking.");
            }

            string normalized = carrier.Trim().ToLowerInvariant();
            switch (normalized)
            {
                case "usps":
                case "ups":
                case "fedex":
                case "dhl_express":
                case "canada_post":
                    return normalized;
                case "dhl":
                    return "dhl_express";
                default:
                    return normalized.Replace(" ", "_");
            }
        }
    }
}
