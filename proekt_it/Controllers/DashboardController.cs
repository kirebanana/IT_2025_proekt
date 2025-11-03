using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using proekt_it.Models;
using proekt_it.ViewModels;
using System;
using System.Collections.Generic;
using System.Data.Entity;
//using System.Data.Entity.DbFunctions;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace proekt_it.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private ApplicationDbContext _context = new ApplicationDbContext();
        private ApplicationUserManager _userManager;

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        [Authorize(Roles = "Instructor")]
        public ActionResult MyCourses()
        {
            var user = UserManager.FindById(User.Identity.GetUserId());
            if (user == null || user.InstructorId == null)
            {
                return View(new List<Course>());
            }

            var courses = _context.Courses
                .Where(c => c.InstructorID == user.InstructorId)
                .ToList();

            return View(courses);
        }

        [Authorize(Roles = "Student")]
        public ActionResult MyEnrollments()
        {
            var user = UserManager.FindById(User.Identity.GetUserId());
            if (user == null || user.StudentId == null)
            {
                return View(new StudentDashboardViewModel { Enrollments = new List<Enrollment>(), UpcomingAssignments = new List<Assignment>() });
            }

            var enrollments = _context.Enrollments
                .Include(e => e.Section.Course)
                .Where(e => e.StudentID == user.StudentId)
                .ToList();

            var enrolledSectionIds = enrollments.Select(e => e.SectionID).ToList();
            // Od Gemini, logikata e moja
            var upcomingAssignments = _context.Assignments
                .Include(a => a.Section.Course)
                .Where(a => enrolledSectionIds.Contains(a.SectionId) &&
                            a.DueDate > DateTime.Now &&
                            a.DueDate <= DbFunctions.AddDays(DateTime.Now, 7))
                .OrderBy(a => a.DueDate)
                .ToList();

            var viewModel = new StudentDashboardViewModel
            {
                Enrollments = enrollments,
                UpcomingAssignments = upcomingAssignments
            };

            return View(viewModel);
        }
    }
}