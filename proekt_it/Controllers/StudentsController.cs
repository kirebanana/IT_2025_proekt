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
    public class StudentsController : Controller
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

        [AllowAnonymous]
        public ActionResult Index()
        {
            return View(db.Students.ToList());
        }

        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(StudentCreateViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                Student student = new Student
                {
                    FirstMidName = viewModel.FirstMidName,
                    LastName = viewModel.LastName,
                    EnrollmentDate = viewModel.EnrollmentDate
                };
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(viewModel);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            var viewModel = new StudentEditViewModel
            {
                Id = student.Id,
                LastName = student.LastName,
                FirstMidName = student.FirstMidName,
                EnrollmentDate = student.EnrollmentDate
            };
            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Edit(StudentEditViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var studentToUpdate = db.Students.Find(viewModel.Id);
                if (studentToUpdate == null)
                {
                    return HttpNotFound();
                }
                studentToUpdate.LastName = viewModel.LastName;
                studentToUpdate.FirstMidName = viewModel.FirstMidName;
                studentToUpdate.EnrollmentDate = viewModel.EnrollmentDate;

                db.Entry(studentToUpdate).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(viewModel);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }

            var linkedUsers = db.Users.Where(u => u.StudentId == id).ToList();
            foreach (var user in linkedUsers)
            {
                user.StudentId = null;
                UserManager.RemoveFromRole(user.Id, "Student");
            }

            db.Students.Remove(student);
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