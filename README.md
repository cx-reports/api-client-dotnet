# .NET API Client for CxReports

This library allows you to connect to the CxReports API from your applications.

## Installation

```bash
dotnet add package CxReports.ApiClient
```

## Example Usage

Add a `CxReports` section to your configuration, e.g. `appsettings.json`:

```json
{
  "CxReports": {
    "BaseUrl": "https://reports.example.com",
    "AuthToken": "<personal access token>",
    "DefaultWorkspaceId": 1,
    "DefaultTimezone": "Europe/Berlin"
  }
}
```

`BaseUrl` can include a sub-path, e.g. `https://example.com/reports`. The default workspace can also be set by code, with `DefaultWorkspaceCode`. `DefaultTimezone` is optional and is used when a request doesn't set its own timezone.

Register the `ICxReportsClient` service at startup:

```csharp
serviceCollection.AddCxReportsApiClient(configuration);
```

Then, resolve the `ICxReportsClient` or inject it into your class:

```csharp
var cxReports = serviceProvider.GetRequiredService<ICxReportsClient>();
```

Now you can interact with the CxReports API:

```csharp
// list all reports for the default workspace
var reports = await cxReports.GetReportsAsync();

// list all workspaces
var workspaces = await cxReports.GetWorkspacesAsync();

// download a PDF report
var pdfResponse = await cxReports.DownloadPdfAsync(new() { 
	Report = new() { TypeCode = "invoice" } 
});

using var stream = await pdfResponse.Content.ReadAsStreamAsync();
using var output = File.Create("invoice.pdf");
stream.CopyTo(output);
```

### Export options

`ExportPdfAsync` sends the options in the request body. Use it for large data and for password protection:

```csharp
var response = await cxReports.ExportPdfAsync(
    null, // default workspace
    new() { TypeCode = "invoice" },
    new()
    {
        Params = new() { ["invoiceId"] = 42 },
        Format = DocumentFileFormat.PDF,
        Password = password,
        AllowPrinting = true,
        AllowCopying = false
    }
);
```

`Password` also protects docx, xlsx and pptx files. `AllowPrinting` and `AllowCopying` apply to PDF only and default to `true`. Html can't be protected.

Set `Accessible = true` in `ReportQueryParams`, `ReportExportRequest` or `AsyncReportGenerationRequest` to get an accessible PDF (PDF/UA-1).

`StartReportExportAsync` generates the file in the background. Check it with `GetReportExportStatusAsync` and download it with `DownloadExportedFileAsync`. `ExcludePages` takes page ids from `GetReportPagesAsync`, not page numbers.

### Jobs

```csharp
var job = new JobKey { Code = "monthly-invoices" };

// repeating a request with the same key returns the existing run instead of starting a new one
var run = await cxReports.StartJobRunAsync(null, job, new() { IdempotencyKey = "invoices-2026-12" });

// Finished stays false while entries wait for review
JobRunStatus status;
do
{
    await Task.Delay(2000);
    status = await cxReports.GetJobRunStatusAsync(null, job, run.JobRunId);
}
while (!status.Finished && !(status.Status.Queued == 0 && status.Status.Review > 0));

// list the entries that failed or expired
var failed = await cxReports.GetJobRunEntriesAsync(
    null,
    job,
    run.JobRunId,
    status: new[] { "failed", "expired" }
);

// deliver what is not delivered yet; leave out entryIds to deliver the whole run
var result = await cxReports.DeliverJobRunAsync(null, job, run.JobRunId, entryIds: new[] { 101, 102 });

// cancel a run; entries that have not started are skipped
await cxReports.CancelJobRunAsync(null, job, run.JobRunId);
```

`Finished` is also true for a cancelled run; check `status.Cancelled`.

`GetJobRunEntriesAsync` returns one page of entries, with the result of each delivery. Use `offset` and `limit` (1 to 1000, default 100) for the other pages. Filters:

- `status`: `queued`, `review`, `completed`, `failed`, `cancelled`, `expired`
- `failure`: `generation`, `delivery`, `partial-delivery`

`DeliverJobRunAsync` takes at most 10000 entry ids. It returns `null` when an older server sends no result.

### Errors

When the server returns an error, the client throws a `CxReportsException` with the server's message and the HTTP `StatusCode`:

```csharp
try
{
    await cxReports.GetReportsAsync();
}
catch (CxReportsException ex)
{
    Console.WriteLine($"{(int?)ex.StatusCode}: {ex.Message}");
}
```

### Server versions

Some features need a newer CxReports server:

| Feature | Server version |
|---|---|
| `Password`, `AllowPrinting`, `AllowCopying` | 1.26.1 |
| `Accessible` | 1.27.0 |
| `Password` for docx, xlsx and pptx, `CancelJobRunAsync` | 1.29.0 |
| `GetJobRunEntriesAsync`, `IdempotencyKey`, `entryIds` and the result of `DeliverJobRunAsync`, `Expired` count | 1.30.0 |

An older server ignores fields it doesn't know:

- Before 1.26.1, `Password` is ignored and the file is not protected.
- Before 1.30.0, `entryIds` is ignored, and every `DeliverJobRunAsync` call sends the whole run again, including entries that were already delivered.

## Playground Project

The `ConsolePlay` project provides the usage examples.

To set up your access variables:

1. Copy the `appSettings.json.sample` file to `appSettings.json`.
2. Open the file in your text editor.
3. Replace the placeholder values with your actual values.

## License

[MIT License](./License.txt)
