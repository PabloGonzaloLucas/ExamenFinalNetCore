using ExamenFinalNetCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalNetCore.Data
{
    public class LibrosContext : DbContext
    {

        public LibrosContext(DbContextOptions<LibrosContext> opt) : base(opt)
        {
        }
        public DbSet<Generos> Generos { get; set; }
        public DbSet<Libros> Libros { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Usuarios> Usuarios { get; set; }
        public DbSet<VistaPedidos> VwPedidos { get; set; }
        //public DbSet<> Generos { get; set; }
    }
}
