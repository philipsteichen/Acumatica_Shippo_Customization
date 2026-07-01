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

        #region UsrSPInsuranceEnabled
        public abstract class usrSPInsuranceEnabled : BqlBool.Field<usrSPInsuranceEnabled> { }

        [PXDBBool]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Add Insurance")]
        public bool? UsrSPInsuranceEnabled { get; set; }
        #endregion

        #region UsrSPReturnLabelEnabled
        public abstract class usrSPReturnLabelEnabled : BqlBool.Field<usrSPReturnLabelEnabled> { }

        [PXDBBool]
        [PXDefault(false, PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Add RS Label")]
        public bool? UsrSPReturnLabelEnabled { get; set; }
        #endregion

        #region UsrSPInsuranceAmount
        public abstract class usrSPInsuranceAmount : BqlDecimal.Field<usrSPInsuranceAmount> { }

        [PXDBDecimal(2)]
        [PXDefault(TypeCode.Decimal, "0.00", PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Total Insured Value", Enabled = false)]
        public decimal? UsrSPInsuranceAmount { get; set; }
        #endregion

        #region UsrSPInsuranceContent
        public abstract class usrSPInsuranceContent : BqlString.Field<usrSPInsuranceContent> { }

        [PXDBString(255, IsUnicode = true)]
        [PXDefault(PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Description")]
        public string UsrSPInsuranceContent { get; set; }
        #endregion

        #region UsrSPInsuranceCurrency
        public abstract class usrSPInsuranceCurrency : BqlString.Field<usrSPInsuranceCurrency> { }

        [PXDBString(3, IsUnicode = false)]
        [PXDefault("USD", PersistingCheck = PXPersistingCheck.Nothing)]
        [PXUIField(DisplayName = "Insurance Currency", Visible = false, Enabled = false)]
        public string UsrSPInsuranceCurrency { get; set; }
        #endregion

        #region UsrSPInsuranceProvider
        public abstract class usrSPInsuranceProvider : BqlString.Field<usrSPInsuranceProvider> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Insurance Provider", Visible = false, Enabled = false)]
        public string UsrSPInsuranceProvider { get; set; }
        #endregion

        #region UsrSPRateObjectID
        public abstract class usrSPRateObjectID : BqlString.Field<usrSPRateObjectID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "Rate Object ID", Visible = false, Enabled = false)]
        public string UsrSPRateObjectID { get; set; }
        #endregion

        #region UsrSPReturnShippoShipmentID
        public abstract class usrSPReturnShippoShipmentID : BqlString.Field<usrSPReturnShippoShipmentID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "RS Shipment ID", Enabled = false)]
        public string UsrSPReturnShippoShipmentID { get; set; }
        #endregion

        #region UsrSPReturnShippoTransactionID
        public abstract class usrSPReturnShippoTransactionID : BqlString.Field<usrSPReturnShippoTransactionID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "RS Transaction ID", Enabled = false)]
        public string UsrSPReturnShippoTransactionID { get; set; }
        #endregion

        #region UsrSPReturnTrackingNumber
        public abstract class usrSPReturnTrackingNumber : BqlString.Field<usrSPReturnTrackingNumber> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "RS Tracking Number", Enabled = false)]
        public string UsrSPReturnTrackingNumber { get; set; }
        #endregion

        #region UsrSPReturnShippingCost
        public abstract class usrSPReturnShippingCost : BqlDecimal.Field<usrSPReturnShippingCost> { }

        [PXDBDecimal(4)]
        [PXUIField(DisplayName = "RS Shipping Cost", Enabled = false)]
        public decimal? UsrSPReturnShippingCost { get; set; }
        #endregion

        #region UsrSPReturnLabelURL
        public abstract class usrSPReturnLabelURL : BqlString.Field<usrSPReturnLabelURL> { }

        [PXDBString(512, IsUnicode = true)]
        [PXUIField(DisplayName = "RS Label URL", Enabled = false)]
        public string UsrSPReturnLabelURL { get; set; }
        #endregion

        #region UsrSPReturnRateObjectID
        public abstract class usrSPReturnRateObjectID : BqlString.Field<usrSPReturnRateObjectID> { }

        [PXDBString(64, IsUnicode = true)]
        [PXUIField(DisplayName = "RS Rate Object ID", Visible = false, Enabled = false)]
        public string UsrSPReturnRateObjectID { get; set; }
        #endregion
    }
}
