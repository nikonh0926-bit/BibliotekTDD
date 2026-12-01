using Microsoft.EntityFrameworkCore;

namespace Bibliotek.Api.Data;

public class BibliotekDbContext : DbContext
{
    public BibliotekDbContext(DbContextOptions<BibliotekDbContext> options) : base(options)
    {
        
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<User> Users {get; set;}
}