using System;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class AssignmentViewModel
    {
        public int AssignmentId { get; set; }

        [Display(Name = "Section")]
        public int SectionId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Display(Name = "Due Date")]
        [DataType(DataType.DateTime)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Possible Points")]
        public int PossiblePoints { get; set; }

        public SelectList SectionList { get; set; }
    }
}