using System.ComponentModel.DataAnnotations;

namespace Biblioteca.API.Entities
{
    public class Autor
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string NombreCompleto { get; set; }
        [Required]
        public DateTime FechaNacimiento { get; set; }
        public string CiudadProcedencia { get; set; }
        [Required, EmailAddress]
        public string CorreoElectronico { get; set; }

        // Relación: Un autor tiene muchos libros
        public virtual ICollection<Libro> Libros { get; set; } = new List<Libro>();
    }
}
