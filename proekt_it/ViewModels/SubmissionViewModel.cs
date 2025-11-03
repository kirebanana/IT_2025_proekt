using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class SubmissionViewModel
    {
        public int SubmissionId { get; set; }

        [Display(Name = "Assignment")]
        public int AssignmentId { get; set; }

        [Display(Name = "Student")]
        public int StudentID { get; set; }

        //  mozhe da e bez score prvichno
        public int? Score { get; set; }

        [Display(Name = "Submission Date")]
        public DateTime SubmissionDate { get; set; }

        public string Content { get; set; }

        public SelectList AssignmentList { get; set; }
        public SelectList StudentList { get; set; }
    }
}