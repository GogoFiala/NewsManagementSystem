using FinalProject.Models.Entity;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Models.DBcontixt
{
    public class NewsContixt : DbContext
    {
        public DbSet<Author> Author { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Article> Articles { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<AuthorArticle> AuthorArticles { get; set; }

        public NewsContixt() : base()
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
=> optionsBuilder.UseSqlServer("Server=.; Initial Catalog=News; Integrated Security = True; Encrypt=True;Trust Server Certificate= True;");
        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {
            //modelBuilder.Entity<AuthorArticle>().HasKey(x => new { x.AuthorId, x.ArticleId});
            //modelBuilder.Entity<Author>().HasCheckConstraint("CK_Author_Address", "Address IN ('Giza', 'Cairo')");
            //modelBuilder.Entity<Author>().HasCheckConstraint("CK_Author_Gender", "Gender IN (0, 1)");
            //modelBuilder.Entity<Subject>().HasIndex(x=>x.Name).IsUnique(true);

            //base.OnModelCreating(modelBuilder);
            //Manager(Author)
    modelBuilder.Entity<Department>()
        .HasOne(d => d.Manager)
        .WithOne() // المدير مش هيكون ليه أكثر من قسم
        .HasForeignKey<Department>(d => d.ManagerId)
        .OnDelete(DeleteBehavior.Restrict);

            // العلاقة One-to-Many بين Department و Authors
            modelBuilder.Entity<Author>()
                .HasOne(a => a.Department)
                .WithMany(d => d.Authors)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AuthorArticle>()
                .HasKey(x => new { x.AuthorId, x.ArticleId });

            modelBuilder.Entity<Author>()
                .HasCheckConstraint("CK_Author_Address", "Address IN ('Giza', 'Cairo')");

            modelBuilder.Entity<Author>()
                .HasCheckConstraint("CK_Author_Gender", "Gender IN (0, 1)");

            modelBuilder.Entity<Subject>()
                .HasIndex(x => x.Name)
                .IsUnique(true);
            base.OnModelCreating(modelBuilder);

        }

        internal object Include(Func<object, object> value)
        {
            throw new NotImplementedException();
        }
    }
}
