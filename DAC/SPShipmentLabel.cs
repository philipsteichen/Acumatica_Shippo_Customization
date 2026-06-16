using System;
using PX.Data;
using PX.Data.BQL;

namespace ShippoAcumatica
{
    [Serializable]
    [PXCacheName("Shippo Shipment Label")]
    public class SPShipmentLabel : IBqlTable
    {
        #region ShipmentNbr
        public abstract class shipmentNbr : BqlString.Field<shipmentNbr> { }

        [PXDBString(15, IsUnicode = true, IsKey = true)]
        [PXDefault]
        [PXUIField(DisplayName = "Shipment Nbr.", Enabled = false)]
        public virtual string ShipmentNbr { get; set; }
        #endregion

        #region LineNbr
        public abstract class lineNbr : BqlInt.Field<lineNbr> { }

        [PXDBInt(IsKey = true)]
        [PXDefault]
        [PXUIField(DisplayName = "Line Nbr.", Enabled = false)]
        public virtual int? LineNbr { get; set; }
        #endregion

        #region LabelType
        public abstract class labelType : BqlString.Field<labelType> { }

        [PXDBString(16, IsUnicode = true)]
        [PXUIField(DisplayName = "Label Type", Enabled = false)]
        public virtual string LabelType { get; set; }
        #endregion

        #region TransactionID
        public abstract class transactionID : BqlString.Field<transactionID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Transaction ID", Enabled = false)]
        public virtual string TransactionID { get; set; }
        #endregion

        #region TrackingNumber
        public abstract class trackingNumber : BqlString.Field<trackingNumber> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Tracking Number", Enabled = false)]
        public virtual string TrackingNumber { get; set; }
        #endregion

        #region LabelURL
        public abstract class labelURL : BqlString.Field<labelURL> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "Label URL", Enabled = false)]
        public virtual string LabelURL { get; set; }
        #endregion

        #region Tstamp
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }

        [PXDBTimestamp]
        public virtual byte[] Tstamp { get; set; }
        #endregion
    }

    [Serializable]
    [PXCacheName("Shippo Label Filter")]
    public class SPShipmentLabelFilter : IBqlTable
    {
        #region ShipmentNbr
        public abstract class shipmentNbr : BqlString.Field<shipmentNbr> { }

        [PXString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Shipment Nbr.", Enabled = false)]
        public virtual string ShipmentNbr { get; set; }
        #endregion
    }
}
