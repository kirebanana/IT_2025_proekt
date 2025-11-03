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
    [Authorize(Roles = "Admin,Instructor")]
    public class AssignmentsController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        // GET: Assignments
        [AllowAnonymous]
        public ActionResult Index()
        {
            var assignments = db.Assignments.Include(a => a.Section.Course);
            return View(assignments.ToList());
        }

        // GET: Assignments/Details/5
        [AllowAnonymous]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Assignment assignment = db.Assignments.Find(id);
            if (assignment == null)
            {
                return HttpNotFound();
            }
            return View(assignment);
        }

        // GET: Assignments/Create
        public ActionResult Create()
        {
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionId = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName");
            return View();
        }

        // POST: Assignments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create([Bind(Include = "AssignmentId,SectionId,Title,Description,DueDate,PossiblePoints")] Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                db.Assignments.Add(assignment);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionId = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", assignment.SectionId);
            return View(assignment);
        }

        // GET: Assignments/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Assignment assignment = db.Assignments.Find(id);
            if (assignment == null)
            {
                return HttpNotFound();
            }
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionId = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", assignment.SectionId);
            return View(assignment);
        }

        // POST: Assignments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Edit([Bind(Include = "AssignmentId,SectionId,Title,Description,DueDate,PossiblePoints")] Assignment assignment)
        {
            if (ModelState.IsValid)
            {
                db.Entry(assignment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            var sections = db.Sections.Include(s => s.Course).ToList();
            ViewBag.SectionId = new SelectList(sections.Select(s => new { SectionId = s.SectionId, DisplayName = s.Course.Title + " (" + s.Semester + ")" }), "SectionId", "DisplayName", assignment.SectionId);
            return View(assignment);
        }

        // POST: Assignments/Delete/5
        [HttpPost]
        public ActionResult Delete(int id)
        {
            Assignment assignment = db.Assignments.Find(id);
            if (assignment == null)
            {
                return HttpNotFound();
            }
            db.Assignments.Remove(assignment);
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