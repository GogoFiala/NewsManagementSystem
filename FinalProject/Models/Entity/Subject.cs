using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FinalProject.Models.Entity
{
    public class Subject
    {
        public int Id { get; set; }  
        [MaxLength(100)]
        public string Name { get; set; }
        //public int NumberOfArticles { get; set; }
        public bool IsNotDeleted { get; set; } = true;

        public ICollection<Article>? Articles { get; set; }

        
    }
}
