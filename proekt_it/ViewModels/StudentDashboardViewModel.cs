using proekt_it.Models;
using System.Collections.Generic;

namespace proekt_it.ViewModels
{
    public class StudentDashboardViewModel
    {
        public IEnumerable<Enrollment> Enrollments { get; set; }
        public IEnumerable<Assignment> UpcomingAssignments { get; set; }
    }
}