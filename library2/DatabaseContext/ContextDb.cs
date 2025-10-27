using library2.Models;
using Microsoft.EntityFrameworkCore;

namespace library2.DatabaseContext
{
    public class ContextDb : DbContext
    {
        public ContextDb(DbContextOptions options) : base(options) 
        {
        }

        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<Reader> Readers { get; set; }
        public DbSet<Rent> Rents { get; set; }
        public DbSet<Status> Statuses { get; set; }
    }
}
