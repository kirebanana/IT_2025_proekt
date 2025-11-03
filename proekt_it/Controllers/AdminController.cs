using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.AspNet.Identity.Owin;
using proekt_it.Models;
using proekt_it.ViewModels;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace proekt_it.Controllers
{
    // Od Gemini dopraven, logikata beshe moja 
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private ApplicationDbContext _context = new ApplicationDbContext();
        private ApplicationUserManager _userManager;
        private RoleManager<IdentityRole> _roleManager;

        public AdminController() { }

        public AdminController(ApplicationUserManager userManager, RoleManager<IdentityRole> roleManager)
        {
            UserManager = userManager;
            RoleManager = roleManager;
        }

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

        public RoleManager<IdentityRole> RoleManager
        {
            get
            {
                return _roleManager ?? new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(_context));
            }
            private set
            {
                _roleManager = value;
            }
        }

        public ActionResult Index()
        {
            ViewBag.TotalStudents = _context.Students.Count();
            ViewBag.TotalInstructors = _context.Instructors.Count();
            ViewBag.TotalCourses = _context.Courses.Count();
            ViewBag.TotalEnrollments = _context.Enrollments.Count();

            var users = UserManager.Users.ToList();
            var userWithRolesList = new List<UserWithRolesViewModel>();

            foreach (var user in users)
            {
                var roles = UserManager.GetRoles(user.Id);
                userWithRolesList.Add(new UserWithRolesViewModel
                {
                    UserId = user.Id,
                    UserName = user.UserName,
                    Roles = string.Join(", ", roles)
                });
            }

            return View(userWithRolesList);
        }

        [HttpGet]
        public ActionResult ManageRoles(string userId)
        {
            var user = UserManager.FindById(userId);
            if (user == null)
            {
                return HttpNotFound();
            }

            var viewModel = new ManageUserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.UserName,
                StudentId = user.StudentId,
                InstructorId = user.InstructorId
            };

            var allRoles = RoleManager.Roles.ToList();
            viewModel.Roles = allRoles.Select(role => new RoleViewModel
            {
                RoleName = role.Name,
                IsSelected = UserManager.IsInRole(user.Id, role.Name)
            }).ToList();

            viewModel.StudentList = new SelectList(_context.Students.ToList(), "Id", "FullName", user.StudentId);
            viewModel.InstructorList = new SelectList(_context.Instructors.ToList(), "Id", "FullName", user.InstructorId);

            return View(viewModel);
        }

        [HttpPost]
        public ActionResult ManageRoles(ManageUserRolesViewModel model)
        {
            var user = UserManager.FindById(model.UserId);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userRoles = UserManager.GetRoles(user.Id);
            UserManager.RemoveFromRoles(user.Id, userRoles.ToArray());

            var selectedRoles = model.Roles.Where(r => r.IsSelected).Select(r => r.RoleName);
            UserManager.AddToRoles(user.Id, selectedRoles.ToArray());

            var studentRole = model.Roles.FirstOrDefault(r => r.RoleName == "Student");
            user.StudentId = (studentRole != null && studentRole.IsSelected) ? model.StudentId : null;

            var instructorRole = model.Roles.FirstOrDefault(r => r.RoleName == "Instructor");
            user.InstructorId = (instructorRole != null && instructorRole.IsSelected) ? model.InstructorId : null;

            UserManager.Update(user);

            return RedirectToAction("Index");
        }
    }
}