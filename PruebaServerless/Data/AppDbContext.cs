using Microsoft.EntityFrameworkCore;
using PruebaServerless.Models;

namespace PruebaServerless.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Departamento> Departamentos { get; set; }
    }
}