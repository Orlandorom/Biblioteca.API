using Biblioteca.API.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.API.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options) { }

        public DbSet<Autor> Autores { get; set; }
        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Aquí podrías agregar configuraciones adicionales (Fluent API) si fuera necesario
        }
    }
}
