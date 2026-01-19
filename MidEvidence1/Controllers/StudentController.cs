using MidEvidence1.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MidEvidence1.Controllers
{
    public class StudentController : Controller
    {
        EvidencedbEntities db = new EvidencedbEntities();
        // GET: Student
        public ActionResult Index()
        {
            var stu = db.Students.Include(a => a.Admissions.Select(s => s.Subject)).OrderByDescending(si => si.Stu_id).ToList();
            return View(stu);
        }

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Create(Student student, int[] sub_id)
        {
            HttpPostedFileBase file = student.PictureFile;
            if (file != null)
            {
                string filename = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                file.SaveAs(Server.MapPath(filename));
                student.Picture = filename;
            }
            foreach (var s in sub_id)
            {
                Admission admission = new Admission()
                {
                    Student = student,
                    Stu_id = student.Stu_id,
                    Sub_id = s
                };
                db.Admissions.Add(admission);
            }
            db.SaveChanges();
            return RedirectToAction("Index");
            //return View();
        }
        [HttpGet]
        public ActionResult Edit(int? id)
        {
            var student = db.Students.Find(id);
            var st = db.Admissions.Where(e => e.Stu_id == student.Stu_id).ToList();
            student.Admissions = st;
            return View(student);
        }
        [HttpPost]
        public ActionResult Edit(Student student, int[] Sub_id)
        {
            if (ModelState.IsValid)
            {
                var std = db.Students.Find(student.Stu_id);

                std.Stu_name = student.Stu_name;
                std.Age = student.Age;
                std.MorningShift = student.MorningShift;
                std.DateOfBirth = student.DateOfBirth;
                HttpPostedFileBase file = student.PictureFile;
                if (file != null)
                {

                    string filename = Path.Combine("/Images/", DateTime.Now.Ticks.ToString() + Path.GetExtension(file.FileName));
                    file.SaveAs(Server.MapPath(filename));
                    std.Picture = filename;
                }
                else
                {
                    std.Picture = student.Picture;
                }
                var existingAdmissions = db.Admissions.Where(a => a.Stu_id == std.Stu_id).ToList();
                db.Admissions.RemoveRange(existingAdmissions);

                foreach (var s in Sub_id)
                {
                    var admission = new Admission
                    {
                        Student = std,
                        Stu_id = std.Stu_id,
                        Sub_id = s
                    };
                    db.Admissions.Add(admission);
                }
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public ActionResult Delete(int? id)
        {

            var student = db.Students.Find(id);
            var suj = db.Admissions.Where(e => e.Stu_id == student.Stu_id).ToList();
            db.Admissions.RemoveRange(suj);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult AddNewSubject(int? id)
        {
            ViewBag.subject = new SelectList(db.Subjects.ToList(), "Sub_id", "Sub_name", id ?? 0);
            return PartialView("_AddNewSubject");
            //return View();
        }

       
        
    }
}