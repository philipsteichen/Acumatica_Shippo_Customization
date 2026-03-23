using System;
using PX.Data;
using PX.Data.BQL;
using PX.Objects.CS;

namespace ShippoAcumatica
{
    [Serializable]
    [PXCacheName("Shippo Carrier Mapping")]
    public class SPCarrierMapping : IBqlTable
    {
        #region LineNbr
        public abstract class lineNbr : BqlInt.Field<lineNbr> { }

        [PXDBIdentity(IsKey = true)]
        [PXUIField(DisplayName = "Line Nbr", Enabled = false)]
        public virtual int? LineNbr { get; set; }
        #endregion

        #region ShipVia
        public abstract class shipVia : BqlString.Field<shipVia> { }

        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Ship Via")]
        [PXSelector(typeof(Search<Carrier.carrierID>),
            SubstituteKey = typeof(Carrier.carrierID),
            DescriptionField = typeof(Carrier.description))]
        public virtual string ShipVia { get; set; }
        #endregion

        #region ShippoCarrierAccount
        public abstract class shippoCarrierAccount : BqlString.Field<shippoCarrierAccount> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Shippo Carrier Account")]
        public virtual string ShippoCarrierAccount { get; set; }
        #endregion

        #region ShippoServiceToken
        public abstract class shippoServiceToken : BqlString.Field<shippoServiceToken> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Shippo Service Token")]
        public virtual string ShippoServiceToken { get; set; }
        #endregion

        #region Active
        public abstract class active : BqlBool.Field<active> { }

        [PXDBBool]
        [PXDefault(true)]
        [PXUIField(DisplayName = "Active")]
        public virtual bool? Active { get; set; }
        #endregion

        #region System Fields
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
        #endregion
    }
}
