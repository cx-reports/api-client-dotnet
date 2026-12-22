using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace CxReports.ApiClient.V1.Models
{
    public class ReportExportRequest
    {
        public JsonObject? Params { get; set; }
        public JsonObject? Data { get; set; }
        public string? Lang { get; set; }
        public string? Timezone { get; set; }

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public DocumentFileFormat? Format { get; set; }

        public bool IncludeAttachments { get; set; }
        public string? Theme { get; set; }
        public string? Template { get; set; }
        public bool Accessible { get; set; }

        // Deliberately not in ReportQueryParams: its values end up in URLs.
        public string? Password { get; set; }

        // Servers before 1.29.0 reject null for these two.
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AllowPrinting { get; set; }

        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public bool? AllowCopying { get; set; }
    }
}
