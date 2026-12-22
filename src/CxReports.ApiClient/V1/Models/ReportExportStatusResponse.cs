using System;
using System.Text.Json.Serialization;
using CxReports.ApiClient.Utilities;

namespace CxReports.ApiClient.V1.Models
{
    public class ReportExportStatusResponse
    {
        public int Id { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public ReportExportStatus? Status { get; set; }

        public bool IsReady { get; set; }
        public string? ErrorMessage { get; set; }

        [JsonConverter(typeof(UtcDateTimeOffsetConverter))]
        public DateTimeOffset? ExpiryTime { get; set; }

        public string? Name { get; set; }
        public long? ContentSize { get; set; }
        public string? ContentType { get; set; }
    }
}
