using PX.Data;

namespace ShippoAcumatica
{
    public class ShippoSetupMaint : PXGraph<ShippoSetupMaint>
    {
        public PXSave<SPSetup> Save;
        public PXCancel<SPSetup> Cancel;

        public PXSelect<SPSetup> Setup;

        public ShippoSetupMaint()
        {
            if (Setup.SelectSingle() == null)
            {
                Setup.Insert(new SPSetup());
            }
        }

        protected virtual void _(Events.RowInserted<SPSetup> e)
        {
        }
    }
}
