using PX.Data;

namespace ShippoAcumatica
{
    public class ShippoCarrierMappingMaint : PXGraph<ShippoCarrierMappingMaint>
    {
        public PXSave<SPCarrierMapping> Save;
        public PXCancel<SPCarrierMapping> Cancel;

        public PXSelect<SPCarrierMapping> Mappings;
    }
}
