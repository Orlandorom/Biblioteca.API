namespace Biblioteca.API.DTOs;

public record LibroCreateDTO(
string Titulo,
int Anio,
string Genero,
int NumeroPaginas,
int AutorId);

public record LibroResponseDTO(
    int Id,
    string Titulo,
    string NombreAutor);
