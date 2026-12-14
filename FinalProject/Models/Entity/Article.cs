using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entity
{
    public class Article
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string image {  get; set; }
        //public string DepartmentName { get; set; }
        [ForeignKey("Department")]
        public int? DepId { get; set; }
        public Department? Department { get; set; }

        [ForeignKey("Subject")]
        public int? SubjectId {  get; set; }
        public Subject? Subject { get; set; }
        public ICollection<AuthorArticle>? AuthorArticl { get; set; }
        public bool IsNotDeleted { get; set; } = true;


    }
}
