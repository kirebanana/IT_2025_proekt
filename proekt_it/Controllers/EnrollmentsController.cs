using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using proekt_it.Models;

namespace proekt_it.Controllers
{
    [Authorize(Roles = "Admin")]
    public class EnrollmentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Enrollments
        [AllowAnonymous]
        public ActionResult Index()
        {
            var enrollments = db.Enrollments.Include(e => e.Section.Course).Include(e => e.Student);
            return View(enrollments.ToList());
        }

        // GET: Enrollments/Details/5
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enrollment enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            return View(enrollment);
        }

        // GET: Enrollments/Create
        public ActionResult Create()
        {
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionID = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName");
            ViewBag.StudentID = new SelectList(db.Students, "Id", "FullName");
            return View();
        }

        // POST: Enrollments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create([Bind(Include = "EnrollmentID,SectionID,StudentID,Grade")] Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                db.Enrollments.Add(enrollment);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionID = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", enrollment.SectionID);
            ViewBag.StudentID = new SelectList(db.Students, "Id", "FullName", enrollment.StudentID);
            return View(enrollment);
        }

        // GET: Enrollments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Enrollment enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionID = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", enrollment.SectionID);
            ViewBag.StudentID = new SelectList(db.Students, "Id", "FullName", enrollment.StudentID);
            return View(enrollment);
        }

        // POST: Enrollments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Edit([Bind(Include = "EnrollmentID,SectionID,StudentID,Grade")] Enrollment enrollment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(enrollment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionID = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", enrollment.SectionID);
            ViewBag.StudentID = new SelectList(db.Students, "Id", "FullName", enrollment.StudentID);
            return View(enrollment);
        }

        // POST: Enrollments/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            Enrollment enrollment = db.Enrollments.Find(id);
            if (enrollment == null)
            {
                return HttpNotFound();
            }
            db.Enrollments.Remove(enrollment);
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