using FinalProject.Models.DBcontixt;
using FinalProject.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class SubjectController : Controller
    {
        NewsContixt DB = new NewsContixt();
        public IActionResult GetAllSubject()
        {
           
            var result = DB.Subjects.Include(s=>s.Articles).ToList();
            return View(result);
        }
        public IActionResult GetSubjectById(int id)
        {
            var result = DB.Subjects.Include(s => s.Articles).FirstOrDefault(x => x.Id == id);
            return View(result);
        }
        public IActionResult Create(Subject subject)
        {
          

           

            return View(subject);
        }
        public IActionResult CreateSubject(Subject subject)
        {
            if (subject.Name != null)
            {
                DB.Subjects.Add(subject);
                DB.SaveChanges();
                return RedirectToAction("GetAllSubject");
            }
            return RedirectToAction("Create", subject);
        }
        public IActionResult Edit(int id)
        {
            var Editsubject = DB.Subjects.FirstOrDefault(x => x.Id == id);
            


            return View(Editsubject);
        }
        public IActionResult Update(Subject subectnew)
        {
            //DB.Students.Update(studentnew);
            var Editsubject = DB.Subjects.FirstOrDefault(x => x.Id == subectnew.Id);
            Editsubject.Name = subectnew.Name;
            Editsubject.IsNotDeleted = subectnew.IsNotDeleted;





            DB.SaveChanges();
            return RedirectToAction("GetAllSubject");

        }
        public IActionResult Delete(int id)
        {
            var result = DB.Subjects.FirstOrDefault(x => x.Id == id);
            result.IsNotDeleted = false;
            DB.SaveChanges();
            return RedirectToAction("GetAllSubject");
        }
    }
}
