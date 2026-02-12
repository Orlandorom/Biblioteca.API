using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Biblioteca.API.Entities
{
    public class Libro
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Titulo { get; set; }
        [Required]
        public int Anio { get; set; }
        [Required]
        public string Genero { get; set; }
        [Required]
        public int NumeroPaginas { get; set; }

        [Required]
        public int AutorId { get; set; }

        [ForeignKey("AutorId")]
        public virtual Autor Autor { get; set; }
    }
}
