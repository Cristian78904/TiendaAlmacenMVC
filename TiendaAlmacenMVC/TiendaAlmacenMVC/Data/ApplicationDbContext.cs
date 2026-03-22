using Microsoft.EntityFrameworkCore;
using TiendaAlmacenMVC.Models;

namespace TiendaAlmacenMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Article> Articles { get; set; }
    }
}