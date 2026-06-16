using System.Collections;
using PX.Data;

namespace ShippoAcumatica
{
    public class ShippoSetupMaint : PXGraph<ShippoSetupMaint>
    {
        public PXSave<SPSetup> Save;
        public PXCancel<SPSetup> Cancel;

        public PXSelect<SPSetup> Setup;

        // Single-record setup screen: return the persisted record on every query and only
        // insert a fresh default when none exists yet. Creating the record in the constructor
        // instead causes the screen to show a blank row on load until Cancel re-queries.
        protected virtual IEnumerable setup()
        {
            SPSetup row = PXSelect<SPSetup>.SelectSingleBound(this, null);
            if (row == null)
            {
                row = (SPSetup)Setup.Cache.Insert();
            }

            yield return row;
        }
    }
}
