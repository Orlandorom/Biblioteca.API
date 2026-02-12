using Biblioteca.API.Data;
using Biblioteca.API.DTOs;
using Biblioteca.API.Entities;
using Biblioteca.API.Exceptions;
using Biblioteca.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.API.Services
{
    public class LibroService : ILibroService
    {
        private readonly BibliotecaContext _context;
        private const int MAX_LIBROS = 10; // Ejemplo de límite

        public LibroService(BibliotecaContext context)
        {
            _context = context;
        }

        public async Task<int> RegistrarLibro(LibroCreateDTO dto)
        {
            // Regla 1: Validar existencia del autor
            var autor = await _context.Autores.FindAsync(dto.AutorId);
            if (autor == null)
                throw new BusinessException("El autor no está registrado");

            // Regla 2: Validar límite máximo de libros global (o por autor, según el requerimiento)
            var totalLibros = await _context.Libros.CountAsync();
            if (totalLibros >= MAX_LIBROS)
                throw new BusinessException("No es posible registrar el libro, se alcanzó el máximo permitido.");

            var nuevoLibro = new Libro
            {
                Titulo = dto.Titulo,
                Anio = dto.Anio,
                Genero = dto.Genero,
                NumeroPaginas = dto.NumeroPaginas,
                AutorId = dto.AutorId
            };

            _context.Libros.Add(nuevoLibro);
            await _context.SaveChangesAsync();

            return nuevoLibro.Id;
        }

        public async Task<IEnumerable<LibroResponseDTO>> ObtenerTodos()
        {
            return await _context.Libros
                .Include(l => l.Autor)
                .Select(l => new LibroResponseDTO(l.Id, l.Titulo, l.Autor.NombreCompleto))
                .ToListAsync();
        }
    }
}
