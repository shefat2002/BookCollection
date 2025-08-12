using Microsoft.EntityFrameworkCore;

namespace BookCollection.Data
{
    public class BookDbContext : DbContext
    {
        public BookDbContext(DbContextOptions<BookDbContext> options) : base(options)
        {
        }
        public DbSet<BookCollection.Models.Book> Books { get; set; } = null!;
        
    }
}
