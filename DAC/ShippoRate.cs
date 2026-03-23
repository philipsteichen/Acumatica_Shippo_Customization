using System;
using PX.Data;
using PX.Data.BQL;

namespace ShippoAcumatica
{
    /// <summary>
    /// In-memory (virtual) DAC for displaying Shippo rate results in the rate selection grid.
    /// Not persisted to the database.
    /// </summary>
    [Serializable]
    [PXCacheName("Shippo Rate")]
    public class ShippoRate : IBqlTable
    {
        #region Selected
        public abstract class selected : BqlBool.Field<selected> { }

        [PXBool]
        [PXUIField(DisplayName = "Selected")]
        public virtual bool? Selected { get; set; }
        #endregion

        #region LineNbr
        public abstract class lineNbr : BqlInt.Field<lineNbr> { }

        [PXInt(IsKey = true)]
        [PXUIField(DisplayName = "Line Nbr", Enabled = false)]
        public virtual int? LineNbr { get; set; }
        #endregion

        #region RateObjectID
        public abstract class rateObjectID : BqlString.Field<rateObjectID> { }

        [PXString(64)]
        [PXUIField(DisplayName = "Rate ID", Enabled = false)]
        public virtual string RateObjectID { get; set; }
        #endregion

        #region Carrier
        public abstract class carrier : BqlString.Field<carrier> { }

        [PXString(64)]
        [PXUIField(DisplayName = "Carrier", Enabled = false)]
        public virtual string Carrier { get; set; }
        #endregion

        #region CarrierAccount
        public abstract class carrierAccount : BqlString.Field<carrierAccount> { }

        [PXString(64)]
        [PXUIField(DisplayName = "Carrier Account", Enabled = false, Visible = false)]
        public virtual string CarrierAccount { get; set; }
        #endregion

        #region Service
        public abstract class service : BqlString.Field<service> { }

        [PXString(64)]
        [PXUIField(DisplayName = "Service Token", Enabled = false)]
        public virtual string Service { get; set; }
        #endregion

        #region ServiceName
        public abstract class serviceName : BqlString.Field<serviceName> { }

        [PXString(128)]
        [PXUIField(DisplayName = "Service", Enabled = false)]
        public virtual string ServiceName { get; set; }
        #endregion

        #region Amount
        public abstract class amount : BqlDecimal.Field<amount> { }

        [PXDecimal(2)]
        [PXUIField(DisplayName = "Price", Enabled = false)]
        public virtual decimal? Amount { get; set; }
        #endregion

        #region Currency
        public abstract class currency : BqlString.Field<currency> { }

        [PXString(3)]
        [PXUIField(DisplayName = "Currency", Enabled = false)]
        public virtual string Currency { get; set; }
        #endregion

        #region TransitDays
        public abstract class transitDays : BqlInt.Field<transitDays> { }

        [PXInt]
        [PXUIField(DisplayName = "Transit Days", Enabled = false)]
        public virtual int? TransitDays { get; set; }
        #endregion
    }
}
