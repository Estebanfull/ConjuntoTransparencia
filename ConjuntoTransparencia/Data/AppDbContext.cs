using Microsoft.EntityFrameworkCore;
using ConjuntoTransparencia.Models;

namespace ConjuntoTransparencia.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Apartamentos> Apartamentos { get; set; }
        public DbSet<Pago> Pagos { get; set; }
        public DbSet<Gastos> Gastos { get; set; }
    }
}