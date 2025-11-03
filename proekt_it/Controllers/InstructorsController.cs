using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using proekt_it.Models;
using proekt_it.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace proekt_it.Controllers
{
    [Authorize(Roles = "Admin")]
    public class InstructorsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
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

        // GET: Instructors
        [AllowAnonymous]
        public ActionResult Index()
        {
            return View(db.Instructors.ToList());
        }

        // GET: Instructors/Details/5
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Instructor instructor = db.Instructors.Find(id);
            if (instructor == null)
            {
                return HttpNotFound();
            }
            return View(instructor);
        }

        // GET: Instructors/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Instructors/Create
        [HttpPost]
        public ActionResult Create(InstructorCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Instructor instructor = new Instructor
                {
                    FirstMidName = viewModel.FirstMidName,
                    LastName = viewModel.LastName,
                    HireDate = viewModel.HireDate
                };
                db.Instructors.Add(instructor);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        // GET: Instructors/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Instructor instructor = db.Instructors.Find(id);
            if (instructor == null)
            {
                return HttpNotFound();
            }
            var viewModel = new InstructorEditViewModel
            {
                Id = instructor.Id,
                LastName = instructor.LastName,
                FirstMidName = instructor.FirstMidName,
                HireDate = instructor.HireDate
            };
            return View(viewModel);
        }

        // POST: Instructors/Edit/5
        [HttpPost]
        public ActionResult Edit(InstructorEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var instructorToUpdate = db.Instructors.Find(viewModel.Id);
                if (instructorToUpdate == null)
                {
                    return HttpNotFound();
                }
                instructorToUpdate.LastName = viewModel.LastName;
                instructorToUpdate.FirstMidName = viewModel.FirstMidName;
                instructorToUpdate.HireDate = viewModel.HireDate;

                db.Entry(instructorToUpdate).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        // POST: Instructors/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            Instructor instructor = db.Instructors.Find(id);
            if (instructor == null)
            {
                return HttpNotFound();
            }

            var linkedUsers = db.Users.Where(u => u.InstructorId == id).ToList();
            foreach (var user in linkedUsers)
            {
                user.InstructorId = null;
                UserManager.RemoveFromRole(user.Id, "Instructor");
            }

            var sectionsToDelete = db.Sections.Where(s => s.InstructorID == id);
            db.Sections.RemoveRange(sectionsToDelete);

            var coursesToDelete = db.Courses.Where(c => c.InstructorID == id);
            db.Courses.RemoveRange(coursesToDelete);

            db.Instructors.Remove(instructor);
            db.SaveChanges();
            return Json(new { success = true });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}