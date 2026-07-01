using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using PX.Data;
using PX.Objects.CR;
using PX.Objects.GL;
using PX.Objects.SO;

namespace ShippoAcumatica
{
    /// <summary>
    /// REST client for the GoShippo API (https://docs.goshippo.com/).
    /// Authentication: ShippoToken header.
    /// </summary>
    public class ShippoApiClient
    {
        private const string LIVE_BASE_URL = "https://api.goshippo.com";
        private const string TEST_BASE_URL = "https://api.goshippo.com";

        private readonly string _apiToken;
        private readonly string _baseUrl;

        public string LastRequestUrl { get; private set; }
        public string LastRequestBody { get; private set; }
        public int? LastResponseCode { get; private set; }
        public string LastResponseBody { get; private set; }

        public ShippoApiClient(string apiToken, bool testMode = false)
        {
            _apiToken = apiToken;
            _baseUrl = testMode ? TEST_BASE_URL : LIVE_BASE_URL;
        }

        #region Public API Methods

        /// <summary>
        /// Creates a Shippo shipment from an Acumatica shipment, returning the shipment object with rates.
        /// </summary>
        public ShippoShipmentResult CreateShipment(PXGraph graph, SOShipment shipment, SPSetup setup, bool isReturn = false, string carrierAccount = null)
        {
            if (shipment == null) throw new ArgumentNullException(nameof(shipment));
            if (setup == null) throw new ArgumentNullException(nameof(setup));
            var shippoExt = shipment.GetExtension<SOShipmentExt>();

            // Get ship-to address from the shipment
            var shipAddress = PXSelect<SOShipmentAddress,
                Where<SOShipmentAddress.addressID, Equal<Required<SOShipmentAddress.addressID>>>>
                .Select(graph, shipment.ShipAddressID)?.TopFirst;

            var shipContact = PXSelect<SOShipmentContact,
                Where<SOShipmentContact.contactID, Equal<Required<SOShipmentContact.contactID>>>>
                .Select(graph, shipment.ShipContactID)?.TopFirst;

            if (shipAddress == null)
            {
                throw new PXException("Shipment ship-to address is missing.");
            }

            if (shipContact == null)
            {
                throw new PXException("Shipment ship-to contact is missing.");
            }

            // Validate required ship-to fields
            string shipToName = !string.IsNullOrWhiteSpace(shipContact.Attention)
                ? shipContact.Attention
                : shipContact.FullName;
            string shipToCompany = shipContact.FullName;
            if (string.IsNullOrWhiteSpace(shipToName))
                throw new PXException("Ship-to address is missing Name.");
            if (string.IsNullOrWhiteSpace(shipAddress.AddressLine1))
                throw new PXException("Ship-to address is missing Street 1.");
            if (string.IsNullOrWhiteSpace(shipAddress.City))
                throw new PXException("Ship-to address is missing City.");
            if (string.IsNullOrWhiteSpace(shipAddress.State))
                throw new PXException("Ship-to address is missing State.");
            if (string.IsNullOrWhiteSpace(shipAddress.PostalCode))
                throw new PXException("Ship-to address is missing Zip/Postal Code.");
            if (string.IsNullOrWhiteSpace(shipAddress.CountryID))
                throw new PXException("Ship-to address is missing Country.");

            // Build the "address_to" object
            var addressTo = new Dictionary<string, object>
            {
                ["name"] = shipToName,
                ["street1"] = shipAddress.AddressLine1,
                ["city"] = shipAddress.City,
                ["state"] = shipAddress.State,
                ["zip"] = shipAddress.PostalCode,
                ["country"] = shipAddress.CountryID,
                ["validate"] = setup.AddressValidation == true
            };

            if (!string.IsNullOrWhiteSpace(shipToCompany) &&
                !string.Equals(shipToCompany, shipToName, StringComparison.OrdinalIgnoreCase))
                addressTo["company"] = shipToCompany;
            if (!string.IsNullOrWhiteSpace(shipAddress.AddressLine2))
                addressTo["street2"] = shipAddress.AddressLine2;
            if (!string.IsNullOrWhiteSpace(shipContact.Phone1))
                addressTo["phone"] = shipContact.Phone1;
            if (!string.IsNullOrWhiteSpace(shipContact.Email))
                addressTo["email"] = shipContact.Email;

            // Get ship-from address. For return labels, address_from is the destination the package
            // comes back to (Shippo treats the from side as the return destination under is_return),
            // so use the configured Return Address preferences when present. Otherwise use the setup
            // From address if configured, falling back to the branch address.
            ShipFromAddress fromAddr;
            if (isReturn && !string.IsNullOrWhiteSpace(setup.ReturnStreet1))
            {
                fromAddr = new ShipFromAddress
                {
                    Name = setup.ReturnName,
                    Company = setup.ReturnName,
                    Street1 = setup.ReturnStreet1,
                    Street2 = setup.ReturnStreet2,
                    City = setup.ReturnCity,
                    State = setup.ReturnState,
                    Zip = setup.ReturnZip,
                    Country = setup.ReturnCountry,
                    Phone = setup.ReturnPhone,
                    Email = setup.ReturnEmail
                };
            }
            else if (!string.IsNullOrWhiteSpace(setup.FromStreet1))
            {
                fromAddr = new ShipFromAddress
                {
                    Name = setup.FromName,
                    Company = setup.FromName,
                    Street1 = setup.FromStreet1,
                    Street2 = setup.FromStreet2,
                    City = setup.FromCity,
                    State = setup.FromState,
                    Zip = setup.FromZip,
                    Country = setup.FromCountry,
                    Phone = setup.FromPhone,
                    Email = setup.FromEmail
                };
            }
            else
            {
                fromAddr = GetShipFromAddress(graph, shipment);
            }

            // When a return label uses the Return Address preferences, report missing fields against
            // that address so the user knows to complete the Return Address (not the ship-from).
            bool usingReturnAddress = isReturn && !string.IsNullOrWhiteSpace(setup.ReturnStreet1);
            string addrLabel = usingReturnAddress ? "Return Address" : "Ship-from address";

            if (string.IsNullOrWhiteSpace(fromAddr.Street1))
                throw new PXException($"{addrLabel} is missing Street 1.");
            if (string.IsNullOrWhiteSpace(fromAddr.City))
                throw new PXException($"{addrLabel} is missing City.");
            if (string.IsNullOrWhiteSpace(fromAddr.State))
                throw new PXException($"{addrLabel} is missing State.");
            if (string.IsNullOrWhiteSpace(fromAddr.Zip))
                throw new PXException($"{addrLabel} is missing Zip/Postal Code.");
            if (string.IsNullOrWhiteSpace(fromAddr.Country))
                throw new PXException($"{addrLabel} is missing Country.");

            var addressFrom = new Dictionary<string, object>
            {
                ["name"] = fromAddr.Name ?? fromAddr.Company,
                ["street1"] = fromAddr.Street1,
                ["city"] = fromAddr.City,
                ["state"] = fromAddr.State,
                ["zip"] = fromAddr.Zip,
                ["country"] = fromAddr.Country,
                ["validate"] = false
            };

            if (!string.IsNullOrWhiteSpace(fromAddr.Company))
                addressFrom["company"] = fromAddr.Company;
            if (!string.IsNullOrWhiteSpace(fromAddr.Street2))
                addressFrom["street2"] = fromAddr.Street2;
            if (!string.IsNullOrWhiteSpace(fromAddr.Phone))
                addressFrom["phone"] = fromAddr.Phone;
            if (!string.IsNullOrWhiteSpace(fromAddr.Email))
                addressFrom["email"] = fromAddr.Email;

            // Build parcel from shipment package details
            var parcels = new List<Dictionary<string, object>>();
            var packages = PXSelect<SOPackageDetailEx,
                Where<SOPackageDetailEx.shipmentNbr, Equal<Required<SOPackageDetailEx.shipmentNbr>>>>
                .Select(graph, shipment.ShipmentNbr);

            // Insurance is applied per box using each package's standard Declared Value.
            // Skip return shipments and boxes with no declared value. The description is shared
            // across all insured boxes from the shipment-level Insurance Description field.
            bool insuranceEnabled = !isReturn && shippoExt?.UsrSPInsuranceEnabled == true;
            string insuranceContent = shippoExt?.UsrSPInsuranceContent?.Trim();
            if (packages.Count > 0)
            {
                foreach (SOPackageDetailEx pkg in packages)
                {
                    var parcel = new Dictionary<string, object>
                    {
                        ["length"] = pkg.Length?.ToString("0.##") ?? "1",
                        ["width"] = pkg.Width?.ToString("0.##") ?? "1",
                        ["height"] = pkg.Height?.ToString("0.##") ?? "1",
                        ["distance_unit"] = setup.DimensionUnit ?? "in",
                        ["weight"] = pkg.Weight?.ToString("0.##") ?? "1",
                        ["mass_unit"] = setup.WeightUnit ?? "lb"
                    };

                    if (insuranceEnabled && pkg.DeclaredValue.HasValue && pkg.DeclaredValue.Value > 0m)
                    {
                        if (string.IsNullOrWhiteSpace(insuranceContent))
                        {
                            throw new PXException("Insurance description is required when insurance is enabled.");
                        }

                        // GoShippo per-parcel extra insurance — omitting provider defaults to XCover
                        parcel["extra"] = new Dictionary<string, object>
                        {
                            ["insurance"] = new Dictionary<string, object>
                            {
                                ["amount"] = pkg.DeclaredValue.Value.ToString("0.00", CultureInfo.InvariantCulture),
                                ["currency"] = "USD",
                                ["content"] = insuranceContent
                            }
                        };
                    }

                    parcels.Add(parcel);
                }
            }
            else
            {
                // Default single parcel if no packages defined
                parcels.Add(new Dictionary<string, object>
                {
                    ["length"] = "10",
                    ["width"] = "8",
                    ["height"] = "4",
                    ["distance_unit"] = setup.DimensionUnit ?? "in",
                    ["weight"] = shipment.ShipmentWeight?.ToString("0.##") ?? "1",
                    ["mass_unit"] = setup.WeightUnit ?? "lb"
                });
            }

            var payload = new Dictionary<string, object>
            {
                ["address_from"] = addressFrom,
                ["address_to"] = addressTo,
                ["parcels"] = parcels,
                ["async"] = false
            };

            // Add return address if configured (different from ship-from).
            // Shippo rejects address_return on return shipments (is_return / return_of), so only send it on forward shipments.
            if (!isReturn && !string.IsNullOrWhiteSpace(setup.ReturnStreet1))
            {
                var addressReturn = new Dictionary<string, object>
                {
                    ["name"] = setup.ReturnName,
                    ["street1"] = setup.ReturnStreet1,
                    ["city"] = setup.ReturnCity,
                    ["state"] = setup.ReturnState,
                    ["zip"] = setup.ReturnZip,
                    ["country"] = setup.ReturnCountry
                };

                if (!string.IsNullOrWhiteSpace(setup.ReturnName))
                    addressReturn["company"] = setup.ReturnName;
                if (!string.IsNullOrWhiteSpace(setup.ReturnStreet2))
                    addressReturn["street2"] = setup.ReturnStreet2;
                if (!string.IsNullOrWhiteSpace(setup.ReturnPhone))
                    addressReturn["phone"] = setup.ReturnPhone;
                if (!string.IsNullOrWhiteSpace(setup.ReturnEmail))
                    addressReturn["email"] = setup.ReturnEmail;

                payload["address_return"] = addressReturn;
            }

            // Filter to the selected carrier for return labels, otherwise use configured carrier filters.
            var carrierAccounts = new List<string>();
            if (!string.IsNullOrWhiteSpace(carrierAccount))
            {
                carrierAccounts.Add(carrierAccount.Trim());
            }
            else if (!string.IsNullOrWhiteSpace(setup.CarrierAccounts))
            {
                foreach (string acct in setup.CarrierAccounts.Split(','))
                {
                    string trimmed = acct.Trim();
                    if (!string.IsNullOrEmpty(trimmed))
                        carrierAccounts.Add(trimmed);
                }
            }

            if (carrierAccounts.Count > 0)
            {
                payload["carrier_accounts"] = carrierAccounts;
            }

            var extra = new Dictionary<string, object>();
            if (isReturn)
            {
                extra["is_return"] = true;
            }

            // Insurance is now applied per parcel (see the package loop above), not shipment-wide.

            if (extra.Count > 0)
            {
                payload["extra"] = extra;
            }

            string json = JsonConvert.SerializeObject(payload);
            string response = Post("/shipments/", json);
            var result = JsonConvert.DeserializeObject<ShippoShipmentResult>(response);

            if (result == null)
            {
                throw new PXException("Shippo returned an empty shipment response.");
            }

            if (!string.IsNullOrEmpty(result.Status) &&
                result.Status.Equals("ERROR", StringComparison.OrdinalIgnoreCase))
            {
                throw new PXException($"Shipment creation failed: {FormatMessages(result.Messages)}");
            }

            if ((result.Rates == null || result.Rates.Count == 0) &&
                result.Messages != null && result.Messages.Count > 0)
            {
                throw new PXException($"Shipment creation returned validation errors: {FormatMessages(result.Messages)}");
            }

            if (result.Rates == null || result.Rates.Count == 0)
            {
                throw new PXException("Shippo returned no rates for this shipment.");
            }

            return result;
        }

        /// <summary>
        /// Purchases a label by creating a transaction with the selected rate.
        /// </summary>
        public ShippoTransactionResult PurchaseLabel(string rateObjectId, string labelFormat = "PDF_4x6")
        {
            if (string.IsNullOrWhiteSpace(rateObjectId))
            {
                throw new PXException("A Shippo rate ID is required to purchase a label.");
            }

            var payload = new Dictionary<string, object>
            {
                ["rate"] = rateObjectId,
                ["label_file_type"] = labelFormat ?? "PDF_4x6",
                ["async"] = false
            };

            string json = JsonConvert.SerializeObject(payload);
            string response = Post("/transactions/", json);
            var result = JsonConvert.DeserializeObject<ShippoTransactionResult>(response);

            if (result == null)
            {
                throw new PXException("Shippo returned an empty transaction response.");
            }

            if (result?.Status == "ERROR")
            {
                string errorMsg = FormatMessages(result.Messages);
                throw new PXException($"Label purchase failed: {errorMsg}");
            }

            return result;
        }

        /// <summary>
        /// Retrieves all transactions for a given rate (one per parcel in multi-parcel shipments).
        /// </summary>
        public List<ShippoTransactionResult> GetTransactionsByRate(string rateObjectId)
        {
            if (string.IsNullOrWhiteSpace(rateObjectId))
            {
                return new List<ShippoTransactionResult>();
            }

            string response = Get($"/transactions?rate={rateObjectId}");
            var listResult = JsonConvert.DeserializeObject<ShippoListResult<ShippoTransactionResult>>(response);
            return listResult?.Results ?? new List<ShippoTransactionResult>();
        }

        /// <summary>
        /// Voids/refunds a purchased label.
        /// </summary>
        public void VoidLabel(string transactionObjectId)
        {
            if (string.IsNullOrWhiteSpace(transactionObjectId))
            {
                throw new PXException("A Shippo transaction ID is required to void a label.");
            }

            var payload = new Dictionary<string, object>
            {
                ["transaction"] = transactionObjectId
            };

            string json = JsonConvert.SerializeObject(payload);
            Post("/refunds/", json);
        }

        /// <summary>
        /// Gets tracking info for a shipment.
        /// </summary>
        public ShippoTrackingResult GetTracking(string carrier, string trackingNumber)
        {
            if (string.IsNullOrWhiteSpace(carrier))
            {
                throw new PXException("A Shippo carrier token is required to refresh tracking.");
            }

            if (string.IsNullOrWhiteSpace(trackingNumber))
            {
                throw new PXException("A tracking number is required to refresh tracking.");
            }

            string response = Get($"/tracks/{carrier}/{trackingNumber}");
            var result = JsonConvert.DeserializeObject<ShippoTrackingResult>(response);

            if (result == null)
            {
                throw new PXException("Shippo returned an empty tracking response.");
            }

            if (result.Messages != null && result.Messages.Count > 0)
            {
                throw new PXException($"Tracking lookup failed: {FormatMessages(result.Messages)}");
            }

            return result;
        }

        /// <summary>
        /// Validates an address via Shippo.
        /// </summary>
        public ShippoAddressResult ValidateAddress(Dictionary<string, object> address)
        {
            address["validate"] = true;
            string json = JsonConvert.SerializeObject(address);
            string response = Post("/addresses/", json);
            return JsonConvert.DeserializeObject<ShippoAddressResult>(response);
        }

        #endregion

        #region HTTP Helpers

        private string Post(string endpoint, string jsonBody)
        {
            LastRequestUrl = endpoint;
            LastRequestBody = jsonBody;
            LastResponseCode = null;
            LastResponseBody = null;

            var request = CreateRequest(endpoint, "POST");
            byte[] data = Encoding.UTF8.GetBytes(jsonBody);
            request.ContentLength = data.Length;

            using (var stream = request.GetRequestStream())
            {
                stream.Write(data, 0, data.Length);
            }

            return ReadResponse(request);
        }

        private string Get(string endpoint)
        {
            LastRequestUrl = endpoint;
            LastRequestBody = null;
            LastResponseCode = null;
            LastResponseBody = null;

            var request = CreateRequest(endpoint, "GET");
            return ReadResponse(request);
        }

        private HttpWebRequest CreateRequest(string endpoint, string method)
        {
            var request = (HttpWebRequest)WebRequest.Create(_baseUrl + endpoint);
            request.Method = method;
            request.ContentType = "application/json";
            request.Headers.Add("Authorization", $"ShippoToken {_apiToken}");
            request.Accept = "application/json";
            request.Timeout = 30000;
            return request;
        }

        private string ReadResponse(HttpWebRequest request)
        {
            try
            {
                using (var response = (HttpWebResponse)request.GetResponse())
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    LastResponseCode = (int)response.StatusCode;
                    LastResponseBody = reader.ReadToEnd();
                    return LastResponseBody;
                }
            }
            catch (WebException ex) when (ex.Response is HttpWebResponse errorResponse)
            {
                using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                {
                    LastResponseCode = (int)errorResponse.StatusCode;
                    LastResponseBody = reader.ReadToEnd();
                    throw new PXException($"Shippo API error ({LastResponseCode}): {LastResponseBody}");
                }
            }
        }

        #endregion

        #region Private Helpers

        private ShipFromAddress GetShipFromAddress(PXGraph graph, SOShipment shipment)
        {
            int? branchID = graph?.Accessinfo?.BranchID;
            if (branchID == null)
            {
                throw new PXException("Shipment branch is missing.");
            }

            var branch = PXSelect<Branch,
                Where<Branch.branchID, Equal<Required<Branch.branchID>>>>
                .Select(graph, branchID)?.TopFirst;

            if (branch == null)
            {
                throw new PXException($"Branch '{branchID}' could not be found.");
            }

            var bAccount = PXSelect<BAccountR,
                Where<BAccountR.bAccountID, Equal<Required<BAccountR.bAccountID>>>>
                .Select(graph, branch.BAccountID)?.TopFirst;

            if (bAccount?.DefAddressID == null)
            {
                throw new PXException($"Branch '{branch.BranchCD}' does not have a default business account address.");
            }

            var address = PXSelect<Address,
                Where<Address.addressID, Equal<Required<Address.addressID>>>>
                .Select(graph, bAccount.DefAddressID)?.TopFirst;

            if (address == null)
            {
                throw new PXException($"Branch '{branch.BranchCD}' does not have a default address.");
            }

            return new ShipFromAddress
            {
                Name = bAccount?.AcctName ?? branch.BranchCD,
                Company = bAccount?.AcctName ?? branch.BranchCD,
                Street1 = address.AddressLine1,
                Street2 = address.AddressLine2,
                City = address.City,
                State = address.State,
                Zip = address.PostalCode,
                Country = address.CountryID
            };
        }

        private static string FormatMessages(List<ShippoMessage> messages)
        {
            if (messages == null || messages.Count == 0)
            {
                return "Unknown Shippo error.";
            }

            return string.Join("; ", messages);
        }

        #endregion
    }

    #region Internal Helper Classes

    internal class ShipFromAddress
    {
        public string Name { get; set; }
        public string Company { get; set; }
        public string Street1 { get; set; }
        public string Street2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string Zip { get; set; }
        public string Country { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }

    #endregion
}
