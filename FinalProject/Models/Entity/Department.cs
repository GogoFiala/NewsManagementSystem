using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entity
{
    public class Department
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime DateCreate { get; set; }
        //public int CountOfArticle { get; set; }
        //public int CountOfAuthor { get; set; }
        public bool IsNotDeleted { get; set; } = true;
        //public int ManagerName { get; set; }
        public ICollection<Article>? Articles { get; set; }

        [ForeignKey("Manager")]
        public int? ManagerId { get; set; }
        public Author? Manager {  get; set; }
        public ICollection<Author>? Authors { get; set; }

    }
}
