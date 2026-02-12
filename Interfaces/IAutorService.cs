using Biblioteca.API.DTOs;
using Biblioteca.API.Entities;

namespace Biblioteca.API.Interfaces
{
    public interface IAutorService
    {
        Task<Autor> RegistrarAutor(AutorCreateDTO dto);
        Task<Autor> ObtenerPorId(int id);

        Task<IEnumerable<Autor>> ObtenerTodos();
    }
}
