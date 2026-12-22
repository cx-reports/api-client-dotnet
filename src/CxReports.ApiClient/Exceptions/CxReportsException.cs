using System;
using System.Net;

namespace CxReports.ApiClient.Exceptions
{
    public class CxReportsException : Exception
    {
        public CxReportsException(string message)
            : base(message) { }

        public CxReportsException(string message, HttpStatusCode statusCode)
            : base(message)
        {
            StatusCode = statusCode;
        }

        public HttpStatusCode? StatusCode { get; }
    }
}
