using System;
using System.ComponentModel.DataAnnotations;

namespace proekt_it.Models
{
    public class Submission
    {
        public int SubmissionId { get; set; }
        public int AssignmentId { get; set; }
        public int StudentID { get; set; }
        public int? Score { get; set; }

        [Display(Name = "Submission Date")]
        [DataType(DataType.DateTime)]
        public DateTime SubmissionDate { get; set; }

        public string Content { get; set; }

        public Assignment Assignment { get; set; }
        public Student Student { get; set; }
    }
}