using FinalProject.Models.DBcontixt;
using FinalProject.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class AuthorController : Controller
    {
        NewsContixt DB = new NewsContixt();
        public IActionResult GetAllAuthor()
        {
          var result = DB.Author.Include(x=>x.Department).Include(y=>y.AuthorArticl).ToList();
            //var result = DB.Students.ToList();

            return View(result);
        }
        public IActionResult GetAuthorById(int id)
        {
            //var result = DB.Students.Where(x=>x.id == id).FirstOrDefault();
            //var student = DB.Students.FirstOrDefault(x => x.id == id);
            var author = DB.Author.Include(s => s.Department).Include(y => y.AuthorArticl).FirstOrDefault(s => s.Id == id);
            return View(author);
        }
        public IActionResult Create(Author author)
        {
            var department = DB.Departments.ToList();

            //ViewData["Student"]=student;
            ViewBag.Author = author;

            return View(department);
        }
        public IActionResult CreateAuthor(Author author)
        {
            //if (author.Name != null)
            //{
                DB.Author.Add(author);
                DB.SaveChanges();
                return RedirectToAction("GetAllAuthor");
            //}
            //return RedirectToAction("Create", author);
        }
        public IActionResult Edit(int id)
        {
            var EditUser = DB.Author.Include(s => s.Department).FirstOrDefault(x => x.Id == id);
            ViewBag.departlist = DB.Departments.ToList();
           

            return View(EditUser);
        }
        public IActionResult Update(Author authornew)
        {
            //DB.Students.Update(studentnew);
            var EditUser = DB.Author.Include(s => s.Department).FirstOrDefault(x => x.Id == authornew.Id);
            EditUser.Name = authornew.Name;
            EditUser.BirthDate = authornew.BirthDate;
            EditUser.Address = authornew.Address;
            EditUser.Gender = authornew.Gender;
            EditUser.DepartmentId = authornew.DepartmentId;
            EditUser.IsNotDeleted = authornew.IsNotDeleted;
            DB.SaveChanges();
            return RedirectToAction("GetAllAuthor");

        }
        public IActionResult Delete(int id)
        {
            var result = DB.Author.FirstOrDefault(x => x.Id == id);
            result.IsNotDeleted = false;
            DB.SaveChanges();
            return RedirectToAction("GetAllAuthor");
        }
    }
}
