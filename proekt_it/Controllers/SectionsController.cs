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
    public class SectionsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Sections
        [AllowAnonymous]
        public ActionResult Index()
        {
            var sections = db.Sections.Include(s => s.Course).Include(s => s.Instructor);
            return View(sections.ToList());
        }

        // GET: Sections/Details/5
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Section section = db.Sections.Find(id);
            if (section == null)
            {
                return HttpNotFound();
            }
            return View(section);
        }

        // GET: Sections/Create
        public ActionResult Create()
        {
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "Title");
            ViewBag.InstructorID = new SelectList(db.Instructors, "Id", "FullName");
            return View();
        }

        // POST: Sections/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create([Bind(Include = "SectionId,CourseID,InstructorID,Semester,RoomNumber,ScheduleTime")] Section section)
        {
            if (ModelState.IsValid)
            {
                db.Sections.Add(section);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "Title", section.CourseID);
            ViewBag.InstructorID = new SelectList(db.Instructors, "Id", "FullName", section.InstructorID);
            return View(section);
        }

        // GET: Sections/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Section section = db.Sections.Find(id);
            if (section == null)
            {
                return HttpNotFound();
            }
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "Title", section.CourseID);
            ViewBag.InstructorID = new SelectList(db.Instructors, "Id", "FullName", section.InstructorID);
            return View(section);
        }

        // POST: Sections/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Edit([Bind(Include = "SectionId,CourseID,InstructorID,Semester,RoomNumber,ScheduleTime")] Section section)
        {
            if (ModelState.IsValid)
            {
                db.Entry(section).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.CourseID = new SelectList(db.Courses, "CourseID", "Title", section.CourseID);
            ViewBag.InstructorID = new SelectList(db.Instructors, "Id", "FullName", section.InstructorID);
            return View(section);
        }

        // POST: Sections/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            Section section = db.Sections.Find(id);
            if (section == null)
            {
                return HttpNotFound();
            }
            db.Sections.Remove(section);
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