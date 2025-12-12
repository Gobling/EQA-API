using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace EqaApi.Models.Eqa
{
    public class AssessmentDetail
    {
        public string Id { get; set; }
        public string TaskCode { get; set; }
        public bool IsNeqasTask { get; set; }
        public string AntigenId { get; set; }

        public DateTime DateCreated { get; set; }

        public AssessmentReferencesApiModel References { get; set; }
    }

    public class AssessmentReferencesApiModel
    {
        public List<AssessmentComment> Comments { get; set; }
        public List<TissueScoreReference> TissueScores { get; set; }
        public List<ParticipantAssessmentReference> ParticipantAssessments { get; set; }
    }

    public class AssessmentComment
    {
        public string Id { get; set; }
        public string Comment { get; set; }
    }

    public class TissueScoreReference
    {
        public string Id { get; set; }
        public string TissueReference { get; set; }
        public string Value { get; set; }
    }

    public class ParticipantAssessmentReference
    {
        public string ParticipantAssessmentId { get; set; }
        public int LabCode { get; set; }
        public bool Scored { get; set; }
    }

}