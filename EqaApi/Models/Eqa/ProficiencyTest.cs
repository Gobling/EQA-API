using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EqaApi.Models.Eqa
{
    public class ProficiencyTestDetail
    {
        public string Id { get; set; }
        public string ProgrammeId { get; set; }
        public string RunId { get; set; }

        public ProficiencyTestStatus Status { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ClosingDate { get; set; }

        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }

        public ProficiencyTestReferencesApiModel References { get; set; }
    }

    public class ProficiencyTestReferencesApiModel
    {
        public List<AssessmentReference> Assessments { get; set; }
    }

    public class AssessmentReference
    {
        public string Id { get; set; }
        public string ProficiencyTaskId { get; set; }
        public string RunLetter { get; set; }

        public Link Link { get; set; }
    }

    public class Link
    {
        public string Href { get; set; }
    }

    public enum ProficiencyTestStatus
    {
        New,
        Issued,
        Closed,
        StatisticsGenerated,
        ResultsUploaded,
        ResultNotificationsSent,
        OpenForScoring,
        Completed
    }

}