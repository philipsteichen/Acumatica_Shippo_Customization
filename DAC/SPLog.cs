using System;
using PX.Data;
using PX.Data.BQL;

namespace ShippoAcumatica
{
    [Serializable]
    [PXCacheName("Shippo Log")]
    public class SPLog : IBqlTable
    {
        #region LogID
        public abstract class logID : BqlInt.Field<logID> { }

        [PXDBIdentity(IsKey = true)]
        [PXUIField(DisplayName = "Log ID", Enabled = false)]
        public virtual int? LogID { get; set; }
        #endregion

        #region CreatedDateTime
        public abstract class createdDateTime : BqlDateTime.Field<createdDateTime> { }

        [PXDBCreatedDateTime]
        [PXUIField(DisplayName = "Date/Time")]
        public virtual DateTime? CreatedDateTime { get; set; }
        #endregion

        #region ActionName
        public abstract class actionName : BqlString.Field<actionName> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Action")]
        public virtual string ActionName { get; set; }
        #endregion

        #region ShipmentNbr
        public abstract class shipmentNbr : BqlString.Field<shipmentNbr> { }

        [PXDBString(15, IsUnicode = true)]
        [PXUIField(DisplayName = "Shipment Nbr.")]
        public virtual string ShipmentNbr { get; set; }
        #endregion

        #region RequestURL
        public abstract class requestURL : BqlString.Field<requestURL> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "Request URL")]
        public virtual string RequestURL { get; set; }
        #endregion

        #region RequestBody
        public abstract class requestBody : BqlString.Field<requestBody> { }

        [PXDBText]
        [PXUIField(DisplayName = "Request Body")]
        public virtual string RequestBody { get; set; }
        #endregion

        #region ResponseCode
        public abstract class responseCode : BqlInt.Field<responseCode> { }

        [PXDBInt]
        [PXUIField(DisplayName = "Response Code")]
        public virtual int? ResponseCode { get; set; }
        #endregion

        #region ResponseBody
        public abstract class responseBody : BqlString.Field<responseBody> { }

        [PXDBText]
        [PXUIField(DisplayName = "Response Body")]
        public virtual string ResponseBody { get; set; }
        #endregion

        #region ErrorMessage
        public abstract class errorMessage : BqlString.Field<errorMessage> { }

        [PXDBString(1024, IsUnicode = true)]
        [PXUIField(DisplayName = "Error Message")]
        public virtual string ErrorMessage { get; set; }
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

        #region Tstamp
        public abstract class tstamp : BqlByteArray.Field<tstamp> { }

        [PXDBTimestamp]
        public virtual byte[] Tstamp { get; set; }
        #endregion
    }

    [Serializable]
    [PXCacheName("Shippo Log Filter")]
    public class SPLogFilter : IBqlTable
    {
        #region FromDate
        public abstract class fromDate : BqlDateTime.Field<fromDate> { }

        [PXDate]
        [PXUIField(DisplayName = "Delete Logs Before")]
        public virtual DateTime? FromDate { get; set; }
        #endregion
    }
}
