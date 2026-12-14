using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models.Entity
{
    public class AuthorArticle
    {
        public int AuthorId { get; set; }
        public int ArticleId { get; set; }
        //public string AuthorName { get; set; }
       
        [Range(typeof(DateTime), "2000-01-01", "2020-12-31")]
        public DateTime PublishDate { get; set; }
    }
}
