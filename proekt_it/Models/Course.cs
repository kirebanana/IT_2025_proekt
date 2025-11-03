using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace proekt_it.Models
{
    public class Course
    {
        // za da ne se generira id za sekoj kurs aftomatski od bazata. od entityframework dokumentacija.
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        [Display(Name = "Number")]
        public int CourseID { get; set; }

        [StringLength(50, MinimumLength = 3)]
        public string Title { get; set; }

        [Range(0, 5)]
        public int Credits { get; set; }

        public int InstructorID { get; set; }

        public Instructor Instructor { get; set; }
        public ICollection<Section> Sections { get; set; }
    }
}