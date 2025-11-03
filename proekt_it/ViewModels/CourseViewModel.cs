using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class CourseViewModel
    {
        public int CourseID { get; set; }

        [StringLength(50, MinimumLength = 3)]
        public string Title { get; set; }

        [Range(0, 5)]
        public int Credits { get; set; }

        [Display(Name = "Instructor")]
        public int InstructorID { get; set; }

        public SelectList Instructors { get; set; }
    }
}