using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace proekt_it.ViewModels
{
    public class SectionViewModel
    {
        public int SectionId { get; set; }

        [Display(Name = "Course")]
        public int CourseID { get; set; }

        [Display(Name = "Instructor")]
        public int InstructorID { get; set; }

        [Required]
        [StringLength(50)]
        public string Semester { get; set; }

        [StringLength(20)]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Schedule")]
        public string ScheduleTime { get; set; }

        public SelectList CourseList { get; set; }
        public SelectList InstructorList { get; set; }
    }
}