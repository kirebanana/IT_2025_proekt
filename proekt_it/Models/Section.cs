using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace proekt_it.Models
{
    public class Section
    {
        public int SectionId { get; set; }
        public int CourseID { get; set; }
        public int InstructorID { get; set; }

        [StringLength(50)]
        public string Semester { get; set; }

        [StringLength(20)]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; }

        [StringLength(100)]
        [Display(Name = "Schedule")]
        public string ScheduleTime { get; set; }

        public Course Course { get; set; }
        public Instructor Instructor { get; set; }
        public ICollection<Enrollment> Enrollments { get; set; }
        public ICollection<Assignment> Assignments { get; set; }
    }
}