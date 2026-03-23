using System;
using PX.Data;

namespace ShippoAcumatica
{
    /// <summary>
    /// Helper class to write entries to the SPLog table for API call auditing.
    /// </summary>
    public static class ShippoLogHelper
    {
        public static void Log(
            PXGraph graph,
            string actionName,
            string shipmentNbr,
            string requestUrl,
            string requestBody,
            int? responseCode,
            string responseBody,
            string errorMessage)
        {
            try
            {
                var logGraph = PXGraph.CreateInstance<PXGraph>();
                var logCache = logGraph.Caches[typeof(SPLog)];
                logCache.Insert(new SPLog
                {
                    ActionName = actionName,
                    ShipmentNbr = shipmentNbr,
                    RequestURL = requestUrl,
                    RequestBody = Truncate(requestBody, 65000),
                    ResponseCode = responseCode,
                    ResponseBody = Truncate(responseBody, 65000),
                    ErrorMessage = Truncate(errorMessage, 1024)
                });

                logCache.Persist(PXDBOperation.Insert);
            }
            catch
            {
                // Logging should never cause the main operation to fail
            }
        }

        private static string Truncate(string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength);
        }
    }
}
