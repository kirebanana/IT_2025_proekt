using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace proekt_it.Models
{
    public class Assignment
    {
        public int AssignmentId { get; set; }
        public int SectionId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Possible Points")]
        public int PossiblePoints { get; set; }

        public Section Section { get; set; }
        public ICollection<Submission> Submissions { get; set; }
    }
}