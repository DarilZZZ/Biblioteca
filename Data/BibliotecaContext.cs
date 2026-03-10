using Microsoft.EntityFrameworkCore;
using BibliotecaApp.Models;


namespace BibliotecaApp.Data
{
    public class BibliotecaContext : DbContext
    {
      public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
        : base(options)
        {
        }

        public DbSet<Libros> Libros { get; set; }
        public DbSet<Autor> Autor { get; set; }
        public DbSet<Categoria> Categoria { get; set; }
    }
}

