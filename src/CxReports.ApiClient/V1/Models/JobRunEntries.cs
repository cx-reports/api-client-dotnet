using System.Collections.Generic;

namespace CxReports.ApiClient.V1.Models
{
    public class JobRunEntries
    {
        public int Total { get; set; }
        public IList<JobRunEntry> Entries { get; set; } = null!;
    }

    public class JobRunEntry
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string Status { get; set; } = null!;
        public string? Failure { get; set; }
        public IList<JobRunEntryDelivery> Deliveries { get; set; } = null!;
    }

    public class JobRunEntryDelivery
    {
        public string Type { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? Message { get; set; }
    }
}
