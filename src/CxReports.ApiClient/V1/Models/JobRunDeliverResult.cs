namespace CxReports.ApiClient.V1.Models
{
    public class JobRunDeliverResult
    {
        public int Entries { get; set; }
        public int Queued { get; set; }
        public int DeliveriesQueued { get; set; }
        public int InProgress { get; set; }
        public int Delivered { get; set; }
        public JobRunDeliverSkipped Skipped { get; set; } = new JobRunDeliverSkipped();
        public string? Message { get; set; }
    }

    public class JobRunDeliverSkipped
    {
        public int GenerationFailed { get; set; }
        public int Generating { get; set; }
        public int DocumentsRemoved { get; set; }
        public int Cancelled { get; set; }
    }
}
