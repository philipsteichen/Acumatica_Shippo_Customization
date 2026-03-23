using System.Web;
using PX.Data;

namespace ShippoAcumatica
{
    public class ShippoRateSelectMaint : PXGraph<ShippoRateSelectMaint>
    {
        public PXSave<SPShipmentRateFilter> Save;
        public PXCancel<SPShipmentRateFilter> Cancel;

        public PXFilter<SPShipmentRateFilter> Filter;
        public PXSelect<SPShipmentRate> AllRates;
        public PXSelect<
            SPShipmentRate,
            Where<SPShipmentRate.shipmentNbr, Equal<Current<SPShipmentRateFilter.shipmentNbr>>>,
            OrderBy<Asc<SPShipmentRate.lineNbr>>> Rates;

        public ShippoRateSelectMaint()
        {
            string shipmentNbr = HttpContext.Current?.Request?.QueryString["ShipmentNbr"];
            if (!string.IsNullOrEmpty(shipmentNbr))
            {
                Filter.Current = Filter.Current ?? new SPShipmentRateFilter();
                Filter.Current.ShipmentNbr = shipmentNbr;
            }
        }

        protected virtual void _(Events.FieldUpdated<SPShipmentRate, SPShipmentRate.selected> e)
        {
            if (e.Row?.Selected != true || string.IsNullOrEmpty(e.Row.ShipmentNbr))
            {
                return;
            }

            foreach (SPShipmentRate rate in PXSelect<
                SPShipmentRate,
                Where<
                    SPShipmentRate.shipmentNbr, Equal<Required<SPShipmentRate.shipmentNbr>>,
                    And<SPShipmentRate.lineNbr, NotEqual<Required<SPShipmentRate.lineNbr>>>>>
                .Select(this, e.Row.ShipmentNbr, e.Row.LineNbr))
            {
                if (rate.Selected == true)
                {
                    rate.Selected = false;
                    AllRates.Update(rate);
                }
            }
        }
    }
