using System;
using PX.Data;
using PX.Data.BQL;

namespace ShippoAcumatica
{
    [Serializable]
    [PXCacheName("Shippo Shipment Rate")]
    public class SPShipmentRate : IBqlTable
    {
        #region ShipmentNbr
        public abstract class shipmentNbr : BqlString.Field<shipmentNbr> { }

        [PXDBString(15, IsKey = true, IsUnicode = true)]
        [PXUIField(DisplayName = "Shipment Nbr.", Enabled = false)]
        public virtual string ShipmentNbr { get; set; }
        #endregion

        #region LineNbr
        public abstract class lineNbr : BqlInt.Field<lineNbr> { }

        [PXDBInt(IsKey = true)]
        [PXUIField(DisplayName = "Line Nbr", Enabled = false)]
        public virtual int? LineNbr { get; set; }
        #endregion

        #region Selected
        public abstract class selected : BqlBool.Field<selected> { }

        [PXDBBool]
        [PXDefault(false)]
        [PXUIField(DisplayName = "Selected")]
        public virtual bool? Selected { get; set; }
        #endregion

        #region RateObjectID
        public abstract class rateObjectID : BqlString.Field<rateObjectID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Rate ID", Enabled = false, Visible = false)]
        public virtual string RateObjectID { get; set; }
        #endregion

        #region Carrier
        public abstract class carrier : BqlString.Field<carrier> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Carrier", Enabled = false)]
        public virtual string Carrier { get; set; }
        #endregion

        #region CarrierAccount
        public abstract class carrierAccount : BqlString.Field<carrierAccount> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Carrier Account", Enabled = false, Visible = false)]
        public virtual string CarrierAccount { get; set; }
        #endregion

        #region Service
        public abstract class service : BqlString.Field<service> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Service Token", Enabled = false, Visible = false)]
        public virtual string Service { get; set; }
        #endregion

        #region ServiceName
        public abstract class serviceName : BqlString.Field<serviceName> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Service", Enabled = false)]
        public virtual string ServiceName { get; set; }
        #endregion

        #region Amount
        public abstract class amount : BqlDecimal.Field<amount> { }

        [PXDBDecimal(2)]
        [PXUIField(DisplayName = "Price", Enabled = false)]
        public virtual decimal? Amount { get; set; }
        #endregion

        #region Currency
        public abstract class currency : BqlString.Field<currency> { }

        [PXDBString(3, IsUnicode = true)]
        [PXUIField(DisplayName = "Currency", Enabled = false)]
        public virtual string Currency { get; set; }
        #endregion

        #region TransitDays
        public abstract class transitDays : BqlInt.Field<transitDays> { }

        [PXDBInt]
        [PXUIField(DisplayName = "Transit Days", Enabled = false)]
        public virtual int? TransitDays { get; set; }
        #endregion

        #region CreatedByID
        public abstract class createdByID : BqlGuid.Field<createdByID> { }

        [PXDBCreatedByID]
        public virtual Guid? CreatedByID { get; set; }
        #endregion

        #region CreatedByScreenID
        public abstract class createdByScreenID : BqlString.Field<createdByScreenID> { }

        [PXDBCreatedByScreenID]
        public virtual string CreatedByScreenID { get; set; }
        #endregion

        #region CreatedDateTime
        public abstract class createdDateTime : BqlDateTime.Field<createdDateTime> { }

        [PXDBCreatedDateTime]
        public virtual DateTime? CreatedDateTime { get; set; }
        #endregion

        #region LastModifiedByID
        public abstract class lastModifiedByID : BqlGuid.Field<lastModifiedByID> { }

        [PXDBLastModifiedByID]
        public virtual Guid? LastModifiedByID { get; set; }
        #endregion

        #region LastModifiedByScreenID
        public abstract class lastModifiedByScreenID : BqlString.Field<lastModifiedByScreenID> { }

        [PXDBLastModifiedByScreenID]
        public virtual string LastModifiedByScreenID { get; set; }
        #endregion

        #region LastModifiedDateTime
        public abstract class lastModifiedDateTime : BqlDateTime.Field<lastModifiedDateTime> { }

        [PXDBLastModifiedDateTime]
        public virtual DateTime? LastModifiedDateTime { get; set; }
        #endregion

        #region Tstamp
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }

        [PXDBTimestamp]
        public virtual byte[] Tstamp { get; set; }
        #endregion
    }

    [Serializable]
    [PXCacheName("Shippo Shipment Rate Filter")]
    public class SPShipmentRateFilter : IBqlTable
    {
        #region ShipmentNbr
        public abstract class shipmentNbr : BqlString.Field<shipmentNbr> { }

        [PXString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Shipment Nbr.", Enabled = false)]
        public virtual string ShipmentNbr { get; set; }
        #endregion
    }
}
