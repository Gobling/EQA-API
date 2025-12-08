using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EqaApi.Models.Eqa
{
    public class AssessmentRunDetail
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime ClosingDate { get; set; }

        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }

        public bool IsTest { get; set; }

        public AssessmentRunReferencesApiModel References { get; set; }
    }

    public class AssessmentRunReferencesApiModel
    {
        public List<ProficiencyTestReference> ProficiencyTests { get; set; }
    }

    public class ProficiencyTestReference
    {
        public string Id { get; set; }
        public string ProgrammeId { get; set; }
        public string ProgrammeShortCode { get; set; }

        public ProficiencyTestStatus Status { get; set; }

        public Link Link { get; set; }
    }

    

}