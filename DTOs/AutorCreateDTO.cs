namespace Biblioteca.API.DTOs;

public record AutorCreateDTO(
    string NombreCompleto,
    DateTime FechaNacimiento,
    string CiudadProcedencia,
    string CorreoElectronico);