using FinalProject.Models.DBcontixt;
using FinalProject.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class DepartmentController : Controller
    {
        NewsContixt DB = new NewsContixt();
        public IActionResult GetAllDepartment(Author author)
        {
            ViewBag.Author = author;
            var result = DB.Departments.ToList();
            return View(result);
        }
        public IActionResult GetDepartmentById(int id)
        {
            var result = DB.Departments.Include(s => s.Authors).Include(s => s.Articles).FirstOrDefault(x => x.Id == id);
            return View(result);
        }
        public IActionResult Create(Department department)
        {
           var author = DB.Author.ToList();

            //ViewData["Student"]=student;
            ViewBag.Department = department;

            return View(author);
        }
        public IActionResult CreateDepartment(Department department)
        {
            if (department.Name != null)
            {
                DB.Departments.Add(department);
            DB.SaveChanges();
            return RedirectToAction("GetAllDepartment");
            }
            return RedirectToAction("Create", department);
        }
        public IActionResult Edit(int id)
        {
            var Editdepartment = DB.Departments.Include(s => s.Authors).FirstOrDefault(x => x.Id == id);
            ViewBag.authorlist = DB.Author.ToList();


            return View(Editdepartment);
        }
        public IActionResult Update(Department departmentnew)
        {
            //DB.Students.Update(studentnew);
            var EditDepartment = DB.Departments.Include(s => s.Authors).FirstOrDefault(x => x.Id == departmentnew.Id);
            EditDepartment.Name = departmentnew.Name;
            EditDepartment.DateCreate = departmentnew.DateCreate;
            EditDepartment.ManagerId= departmentnew.ManagerId;
            EditDepartment.IsNotDeleted = departmentnew.IsNotDeleted;


            DB.SaveChanges();
            return RedirectToAction("GetAllDepartment");

        }
        public IActionResult Delete(int id)
        {
            var result = DB.Departments.FirstOrDefault(x => x.Id == id);
            result.IsNotDeleted = false;
            DB.SaveChanges();
            return RedirectToAction("GetAllDepartment");
        }
    }
}
