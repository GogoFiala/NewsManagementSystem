using FinalProject.Models.DBcontixt;
using FinalProject.Models.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Controllers
{
    public class ArticleController : Controller
    {
        NewsContixt DB = new NewsContixt();
        public IActionResult GetAllArticle()
        {
            var result = DB.Articles.Include(s=>s.Department).Include(s => s.AuthorArticl).ToList();
            return View(result);
        }
        public IActionResult GetArticleById(int id)
        {
            var result = DB.Articles.Include(s => s.Department).Include(s => s.AuthorArticl).FirstOrDefault(x => x.Id == id);
            return View(result);
        }
        public IActionResult Create(Article article)
        {

            var department = DB.Departments.ToList();


            
            ViewBag.Article = article;
            ViewBag.Subject = DB.Subjects.ToList();
           



            return View(department);
        }

        public IActionResult CreateArticle(Article article)
        {
            if (article.Name != null)
            {
                DB.Articles.Add(article);
              
                DB.SaveChanges();
                return RedirectToAction("GetAllArticle");
            }
            return RedirectToAction("Create", article);
        }


        public IActionResult Edit(int id)
        {
            var EditArticle = DB.Articles.Include(s => s.Department).Include(s => s.Subject).Include(s => s.AuthorArticl).FirstOrDefault(x => x.Id == id);
            ViewBag.departlist = DB.Departments.ToList();
            ViewBag.subjectlist = DB.Subjects.ToList();
           


            return View(EditArticle);
        }
        public IActionResult Update(Article articlenew, AuthorArticle authorArticle)
        {
            
            var Editarticle = DB.Articles.Include(s => s.Department).Include(s => s.Subject).Include(s => s.AuthorArticl).FirstOrDefault(x => x.Id == articlenew.Id);
            var authorarticle = DB.AuthorArticles.FirstOrDefault(x => x.ArticleId == articlenew.Id);
            Editarticle.Name = articlenew.Name;
            Editarticle.image = articlenew.image;
            Editarticle.DepId = articlenew.DepId;
            Editarticle.SubjectId = articlenew.SubjectId;
         authorarticle.PublishDate=authorArticle.PublishDate;




            DB.SaveChanges();
            return RedirectToAction("GetAllArticle");

        }
        public IActionResult Delete(int id)
        {
            var result = DB.Articles.FirstOrDefault(x => x.Id == id);
            result.IsNotDeleted = false;
            DB.SaveChanges();
            return RedirectToAction("GetAllArticle");
        }
    }
}
