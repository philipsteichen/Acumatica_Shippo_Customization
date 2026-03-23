using System;
using PX.Data;
using PX.Data.BQL;

namespace ShippoAcumatica
{
    [Serializable]
    [PXCacheName("Shippo Setup")]
    public class SPSetup : IBqlTable
    {
        #region SetupID
        public abstract class setupID : BqlBool.Field<setupID> { }

        [PXDBBool(IsKey = true)]
        [PXDefault(false)]
        [PXUIField(Visible = false, Enabled = false)]
        public virtual bool? SetupID { get; set; }
        #endregion

        #region ApiToken
        public abstract class apiToken : BqlString.Field<apiToken> { }

        [PXDBString(256, IsUnicode = true)]
        [PXUIField(DisplayName = "API Token")]
        public virtual string ApiToken { get; set; }
        #endregion

        #region TestMode
        public abstract class testMode : BqlBool.Field<testMode> { }

        [PXDBBool]
        [PXDefault(false)]
        [PXUIField(DisplayName = "Test Mode")]
        public virtual bool? TestMode { get; set; }
        #endregion

        #region DefaultCarrierAccount
        public abstract class defaultCarrierAccount : BqlString.Field<defaultCarrierAccount> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Default Carrier Account")]
        public virtual string DefaultCarrierAccount { get; set; }
        #endregion

        #region DefaultParcelTemplate
        public abstract class defaultParcelTemplate : BqlString.Field<defaultParcelTemplate> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Default Parcel Template")]
        public virtual string DefaultParcelTemplate { get; set; }
        #endregion

        #region WeightUnit
        public abstract class weightUnit : BqlString.Field<weightUnit> { }

        [PXDBString(5, IsUnicode = true)]
        [PXDefault("lb")]
        [PXUIField(DisplayName = "Weight Unit")]
        [PXStringList(
            new[] { "lb", "kg", "oz", "g" },
            new[] { "Pounds (lb)", "Kilograms (kg)", "Ounces (oz)", "Grams (g)" })]
        public virtual string WeightUnit { get; set; }
        #endregion

        #region DimensionUnit
        public abstract class dimensionUnit : BqlString.Field<dimensionUnit> { }

        [PXDBString(5, IsUnicode = true)]
        [PXDefault("in")]
        [PXUIField(DisplayName = "Dimension Unit")]
        [PXStringList(
            new[] { "in", "cm" },
            new[] { "Inches (in)", "Centimeters (cm)" })]
        public virtual string DimensionUnit { get; set; }
        #endregion

        #region LabelFormat
        public abstract class labelFormat : BqlString.Field<labelFormat> { }

        [PXDBString(20, IsUnicode = true)]
        [PXDefault("PDF_4x6")]
        [PXUIField(DisplayName = "Label Format")]
        [PXStringList(
            new[] { "PDF_4x6", "PDF", "PDF_A4", "PDF_A6", "PNG", "ZPLII" },
            new[] { "PDF 4x6", "PDF 8.5x11", "PDF A4", "PDF A6", "PNG 4x6", "ZPL II 4x6" })]
        public virtual string LabelFormat { get; set; }
        #endregion

        #region CarrierAccounts
        public abstract class carrierAccounts : BqlString.Field<carrierAccounts> { }

        [PXDBString(1024, IsUnicode = true)]
        [PXUIField(DisplayName = "Carrier Accounts")]
        public virtual string CarrierAccounts { get; set; }
        #endregion

        #region AddressValidation
        public abstract class addressValidation : BqlBool.Field<addressValidation> { }

        [PXDBBool]
        [PXDefault(true)]
        [PXUIField(DisplayName = "Auto-Validate Addresses")]
        public virtual bool? AddressValidation { get; set; }
        #endregion

        #region FromName
        public abstract class fromName : BqlString.Field<fromName> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Company/Name")]
        public virtual string FromName { get; set; }
        #endregion

        #region FromPhone
        public abstract class fromPhone : BqlString.Field<fromPhone> { }

        [PXDBString(50, IsUnicode = true)]
        [PXUIField(DisplayName = "Phone")]
        public virtual string FromPhone { get; set; }
        #endregion

        #region FromEmail
        public abstract class fromEmail : BqlString.Field<fromEmail> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Email")]
        public virtual string FromEmail { get; set; }
        #endregion

        #region FromStreet1
        public abstract class fromStreet1 : BqlString.Field<fromStreet1> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Street 1")]
        public virtual string FromStreet1 { get; set; }
        #endregion

        #region FromStreet2
        public abstract class fromStreet2 : BqlString.Field<fromStreet2> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Street 2")]
        public virtual string FromStreet2 { get; set; }
        #endregion

        #region FromCity
        public abstract class fromCity : BqlString.Field<fromCity> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "City")]
        public virtual string FromCity { get; set; }
        #endregion

        #region FromState
        public abstract class fromState : BqlString.Field<fromState> { }

        [PXDBString(50, IsUnicode = true)]
        [PXUIField(DisplayName = "State")]
        public virtual string FromState { get; set; }
        #endregion

        #region FromZip
        public abstract class fromZip : BqlString.Field<fromZip> { }

        [PXDBString(20, IsUnicode = true)]
        [PXUIField(DisplayName = "Postal Code")]
        public virtual string FromZip { get; set; }
        #endregion

        #region FromCountry
        public abstract class fromCountry : BqlString.Field<fromCountry> { }

        [PXDBString(2, IsUnicode = true)]
        [PXUIField(DisplayName = "Country")]
        public virtual string FromCountry { get; set; }
        #endregion

        #region ReturnName
        public abstract class returnName : BqlString.Field<returnName> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Company/Name")]
        public virtual string ReturnName { get; set; }
        #endregion

        #region ReturnPhone
        public abstract class returnPhone : BqlString.Field<returnPhone> { }

        [PXDBString(50, IsUnicode = true)]
        [PXUIField(DisplayName = "Phone")]
        public virtual string ReturnPhone { get; set; }
        #endregion

        #region ReturnEmail
        public abstract class returnEmail : BqlString.Field<returnEmail> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Email")]
        public virtual string ReturnEmail { get; set; }
        #endregion

        #region ReturnStreet1
        public abstract class returnStreet1 : BqlString.Field<returnStreet1> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Street 1")]
        public virtual string ReturnStreet1 { get; set; }
        #endregion

        #region ReturnStreet2
        public abstract class returnStreet2 : BqlString.Field<returnStreet2> { }

        [PXDBString(128, IsUnicode = true)]
        [PXUIField(DisplayName = "Street 2")]
        public virtual string ReturnStreet2 { get; set; }
        #endregion

        #region ReturnCity
        public abstract class returnCity : BqlString.Field<returnCity> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "City")]
        public virtual string ReturnCity { get; set; }
        #endregion

        #region ReturnState
        public abstract class returnState : BqlString.Field<returnState> { }

        [PXDBString(50, IsUnicode = true)]
        [PXUIField(DisplayName = "State")]
        public virtual string ReturnState { get; set; }
        #endregion

        #region ReturnZip
        public abstract class returnZip : BqlString.Field<returnZip> { }

        [PXDBString(20, IsUnicode = true)]
        [PXUIField(DisplayName = "Postal Code")]
        public virtual string ReturnZip { get; set; }
        #endregion

        #region ReturnCountry
        public abstract class returnCountry : BqlString.Field<returnCountry> { }

        [PXDBString(2, IsUnicode = true)]
        [PXUIField(DisplayName = "Country")]
        public virtual string ReturnCountry { get; set; }
        #endregion

        #region WebhookURL
        public abstract class webhookURL : BqlString.Field<webhookURL> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "Webhook URL")]
        public virtual string WebhookURL { get; set; }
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
