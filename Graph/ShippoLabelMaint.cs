using System.Collections;
using System.Web;
using PX.Data;

namespace ShippoAcumatica
{
    public class ShippoLabelMaint : PXGraph<ShippoLabelMaint>
    {
        public PXCancel<SPShipmentLabelFilter> Cancel;

        public PXFilter<SPShipmentLabelFilter> Filter;
        public PXSelect<
            SPShipmentLabel,
            Where<SPShipmentLabel.shipmentNbr, Equal<Current<SPShipmentLabelFilter.shipmentNbr>>>,
            OrderBy<Asc<SPShipmentLabel.lineNbr>>> Labels;

        public ShippoLabelMaint()
        {
            string shipmentNbr = HttpContext.Current?.Request?.QueryString["ShipmentNbr"];
            if (!string.IsNullOrEmpty(shipmentNbr))
            {
                Filter.Current = Filter.Current ?? new SPShipmentLabelFilter();
                Filter.Current.ShipmentNbr = shipmentNbr;
            }
        }

        public PXAction<SPShipmentLabelFilter> OpenLabel;

        [PXButton]
        [PXUIField(DisplayName = "Open Label")]
        protected virtual IEnumerable openLabel(PXAdapter adapter)
        {
            SPShipmentLabel label = Labels.Current;
            if (label != null && !string.IsNullOrEmpty(label.LabelURL))
            {
                throw new PXRedirectToUrlException(label.LabelURL, PXBaseRedirectException.WindowMode.New, "Open Label");
            }
            return adapter.Get();
        }
    }
}
