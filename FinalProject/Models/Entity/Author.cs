using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FinalProject.Models.Entity
{
    public class Author
    {
        public int Id { get; set; }
        public string Name { get; set; }
        [Range(typeof(DateTime), "1975-01-01", "2005-12-31")]
        public DateTime BirthDate { get; set; }
        [MaxLength(100)]
        public string Address { get; set; } //valid 
        [NotMapped]
        public int Age => DateTime.Now.Year - BirthDate.Year;
        public Gender? Gender { get; set; }
        [ForeignKey("Department")]
        public int? DepartmentId { get; set; } //مع القسم
        public Department? Department { get; set; }
        public ICollection<AuthorArticle>? AuthorArticl { get; set; } //مع المقال
        //public Department? MangDepartments { get; set; }
        //public int CountOfArticles { get; set; }
        public bool IsNotDeleted { get; set; } = true;

        public bool IsAge() => Age > 20 && Age < 50;



    }
}
