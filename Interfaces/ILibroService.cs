using Biblioteca.API.DTOs;

namespace Biblioteca.API.Interfaces
{
    public interface ILibroService
    {
        Task<int> RegistrarLibro(LibroCreateDTO dto);
        Task<IEnumerable<LibroResponseDTO>> ObtenerTodos();
    }
}
