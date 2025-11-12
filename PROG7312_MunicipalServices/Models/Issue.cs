using System;

namespace PROG7312_MunicipalServices.Models
{
    public class Issue
    {
        public int RequestID { get; set; }

        public string Location { get; set; }

        public string Category { get; set; }

        public string Description { get; set; }

        public string AttachmentPath { get; set; }

        public RequestStatus Status { get; set; } = RequestStatus.Submitted;

        public int Priority { get; set; } = 5;

        public DateTime SubmittedAt { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"#{RequestID} [{Category}] {Location} - {Status}";
        }
    }

    public enum RequestStatus
    {
        Submitted,
        InProgress,
        Resolved,
        Closed
    }
}

