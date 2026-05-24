using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using bibliotekaAPI.Models;

namespace bibliotekaAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<bibliotekaAPI.Models.Author> Authors { get; set; } = default!;
        public DbSet<bibliotekaAPI.Models.Book> Books { get; set; } = default!;
        public DbSet<bibliotekaAPI.Models.Copy> Copies { get; set; } = default!;
    }
}
