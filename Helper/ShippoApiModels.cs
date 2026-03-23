using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ShippoAcumatica
{
    /// <summary>
    /// Generic list response wrapper for Shippo paginated endpoints.
    /// </summary>
    public class ShippoListResult<T>
    {
        [JsonProperty("count")]
        public int Count { get; set; }

        [JsonProperty("results")]
        public List<T> Results { get; set; } = new List<T>();
    }

    /// <summary>
    /// Response model for POST /shipments/
    /// </summary>
    public class ShippoShipmentResult
    {
        [JsonProperty("object_id")]
        public string ObjectId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("rates")]
        public List<ShippoRateResult> Rates { get; set; } = new List<ShippoRateResult>();

        [JsonProperty("messages")]
        public List<ShippoMessage> Messages { get; set; }
    }

    /// <summary>
    /// A rate option returned within a shipment.
    /// </summary>
    public class ShippoRateResult
    {
        [JsonProperty("object_id")]
        public string ObjectId { get; set; }

        [JsonProperty("carrier_account")]
        public string CarrierAccount { get; set; }

        [JsonProperty("provider")]
        public string Provider { get; set; }

        [JsonProperty("servicelevel")]
        public ShippoServiceLevel ServiceLevel { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("currency")]
        public string Currency { get; set; }

        [JsonProperty("estimated_days")]
        public int? EstimatedDays { get; set; }

        [JsonProperty("arrives_by")]
        public string ArrivesBy { get; set; }

        [JsonProperty("duration_terms")]
        public string DurationTerms { get; set; }
    }

    public class ShippoServiceLevel
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }

    /// <summary>
    /// Response model for POST /transactions/ (label purchase).
    /// </summary>
    public class ShippoTransactionResult
    {
        [JsonProperty("object_id")]
        public string ObjectId { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("tracking_number")]
        public string TrackingNumber { get; set; }

        [JsonProperty("label_url")]
        public string LabelUrl { get; set; }

        [JsonProperty("commercial_invoice_url")]
        public string CommercialInvoiceUrl { get; set; }

        [JsonProperty("tracking_status")]
        [JsonConverter(typeof(TrackingStatusConverter))]
        public ShippoTrackingStatusInfo TrackingStatus { get; set; }

        [JsonProperty("rate")]
        public string RateId { get; set; }

        [JsonProperty("messages")]
        public List<ShippoMessage> Messages { get; set; }
    }

    /// <summary>
    /// Response model for GET /tracks/{carrier}/{tracking_number}
    /// </summary>
    public class ShippoTrackingResult
    {
        [JsonProperty("tracking_number")]
        public string TrackingNumber { get; set; }

        [JsonProperty("carrier")]
        public string Carrier { get; set; }

        [JsonProperty("tracking_status")]
        [JsonConverter(typeof(TrackingStatusConverter))]
        public ShippoTrackingStatusInfo TrackingStatus { get; set; }

        [JsonProperty("tracking_history")]
        public List<ShippoTrackingStatusInfo> TrackingHistory { get; set; }

        [JsonProperty("eta")]
        public DateTime? Eta { get; set; }

        [JsonProperty("messages")]
        public List<ShippoMessage> Messages { get; set; }
    }

    public class ShippoTrackingStatusInfo
    {
        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("status_details")]
        public string StatusDetails { get; set; }

        [JsonProperty("status_date")]
        public DateTime? StatusDate { get; set; }

        [JsonProperty("location")]
        public ShippoLocation Location { get; set; }

        public override string ToString() => Status ?? "";
    }

    public class ShippoLocation
    {
        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("zip")]
        public string Zip { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }
    }

    /// <summary>
    /// Response model for POST /addresses/ with validate=true.
    /// </summary>
    public class ShippoAddressResult
    {
        [JsonProperty("object_id")]
        public string ObjectId { get; set; }

        [JsonProperty("is_complete")]
        public bool? IsComplete { get; set; }

        [JsonProperty("validation_results")]
        public ShippoValidationResults ValidationResults { get; set; }
    }

    public class ShippoValidationResults
    {
        [JsonProperty("is_valid")]
        public bool? IsValid { get; set; }

        [JsonProperty("messages")]
        public List<ShippoMessage> Messages { get; set; }
    }

    /// <summary>
    /// Generic Shippo API message (used in errors and validation).
    /// </summary>
    public class ShippoMessage
    {
        [JsonProperty("source")]
        public string Source { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("text")]
        public string Text { get; set; }

        public override string ToString() => Text ?? $"{Source}: {Code}";
    }

    /// <summary>
    /// Handles tracking_status being either a string ("UNKNOWN") or an object.
    /// </summary>
    public class TrackingStatusConverter : JsonConverter<ShippoTrackingStatusInfo>
    {
        public override ShippoTrackingStatusInfo ReadJson(JsonReader reader, Type objectType, ShippoTrackingStatusInfo existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);
            if (token.Type == JTokenType.String)
            {
                return new ShippoTrackingStatusInfo { Status = token.ToString() };
            }
            if (token.Type == JTokenType.Object)
            {
                return token.ToObject<ShippoTrackingStatusInfo>();
            }
            return null;
        }

        public override void WriteJson(JsonWriter writer, ShippoTrackingStatusInfo value, JsonSerializer serializer)
        {
            serializer.Serialize(writer, value);
        }
    }
}
