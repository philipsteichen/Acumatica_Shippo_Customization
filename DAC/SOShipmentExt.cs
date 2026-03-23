using System;
using PX.Data;
using PX.Data.BQL;
using PX.Objects.SO;

namespace ShippoAcumatica
{
    [Serializable]
    public sealed class SOShipmentExt : PXCacheExtension<SOShipment>
    {
        public static bool IsActive() => true;

        #region UsrSPShippoShipmentID
        public abstract class usrSPShippoShipmentID : BqlString.Field<usrSPShippoShipmentID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Shippo Shipment ID", Enabled = false)]
        public string UsrSPShippoShipmentID { get; set; }
        #endregion

        #region UsrSPShippoTransactionID
        public abstract class usrSPShippoTransactionID : BqlString.Field<usrSPShippoTransactionID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Shippo Transaction ID", Enabled = false)]
        public string UsrSPShippoTransactionID { get; set; }
        #endregion

        #region UsrSPCarrier
        public abstract class usrSPCarrier : BqlString.Field<usrSPCarrier> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Carrier", Enabled = false)]
        public string UsrSPCarrier { get; set; }
        #endregion

        #region UsrSPService
        public abstract class usrSPService : BqlString.Field<usrSPService> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Service", Enabled = false)]
        public string UsrSPService { get; set; }
        #endregion

        #region UsrSPTrackingNumber
        public abstract class usrSPTrackingNumber : BqlString.Field<usrSPTrackingNumber> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "Tracking Number", Enabled = false)]
        public string UsrSPTrackingNumber { get; set; }
        #endregion

        #region UsrSPShippingCost
        public abstract class usrSPShippingCost : BqlDecimal.Field<usrSPShippingCost> { }

        [PXDBDecimal(4)]
        [PXUIField(DisplayName = "Shipping Cost", Enabled = false)]
        public decimal? UsrSPShippingCost { get; set; }
        #endregion

        #region UsrSPLabelURL
        public abstract class usrSPLabelURL : BqlString.Field<usrSPLabelURL> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "Label URL", Enabled = false)]
        public string UsrSPLabelURL { get; set; }
        #endregion

        #region UsrSPLabelCreateDate
        public abstract class usrSPLabelCreateDate : BqlDateTime.Field<usrSPLabelCreateDate> { }

        [PXDBDate]
        [PXUIField(DisplayName = "Label Created", Enabled = false)]
        public DateTime? UsrSPLabelCreateDate { get; set; }
        #endregion

        #region UsrSPTrackingStatus
        public abstract class usrSPTrackingStatus : BqlString.Field<usrSPTrackingStatus> { }

        [PXDBString(32, IsUnicode = true)]
        [PXUIField(DisplayName = "Tracking Status", Enabled = false)]
        public string UsrSPTrackingStatus { get; set; }
        #endregion

        #region UsrSPRateObjectID
        public abstract class usrSPRateObjectID : BqlString.Field<usrSPRateObjectID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Rate Object ID", Visible = false, Enabled = false)]
        public string UsrSPRateObjectID { get; set; }
        #endregion
    }
}
