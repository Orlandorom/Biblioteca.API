using Biblioteca.API.Data;
using Biblioteca.API.DTOs;
using Biblioteca.API.Entities;
using Biblioteca.API.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.API.Services
{
    public class AutorService : IAutorService
    {
        private readonly BibliotecaContext _context;

        public AutorService(BibliotecaContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Autor>> ObtenerTodos()
        {
            return await _context.Autores.ToListAsync();
        }

        public async Task<Autor> RegistrarAutor(AutorCreateDTO dto)
        {
            var autor = new Autor
            {
                NombreCompleto = dto.NombreCompleto,
                FechaNacimiento = dto.FechaNacimiento,
                CiudadProcedencia = dto.CiudadProcedencia,
                CorreoElectronico = dto.CorreoElectronico
            };

            _context.Autores.Add(autor);
            await _context.SaveChangesAsync();
            return autor;
        }

        public async Task<Autor> ObtenerPorId(int id)
        {
            return await _context.Autores.FindAsync(id);
        }
    }
}   