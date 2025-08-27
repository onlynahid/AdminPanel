using Microsoft.EntityFrameworkCore;

namespace PustokApp.Models.Data
{
    public class PustokAppDb:DbContext
    {
        public PustokAppDb(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Slide> slide { get; set; }
        public DbSet<BookImage> bookimage { get; set; }
        public DbSet<Book> book { get; set; }
        public DbSet<Author> author { get; set; }
        public DbSet<Genre> genre { get; set; }

    }
}
