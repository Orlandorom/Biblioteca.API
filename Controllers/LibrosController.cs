using Biblioteca.API.DTOs;
using Biblioteca.API.Exceptions;
using Biblioteca.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroService _libroService;
        public LibrosController(ILibroService libroService)
        {
            _libroService = libroService;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] LibroCreateDTO dto)
        {
            try
            {
                var id = await _libroService.RegistrarLibro(dto);
                return Ok(new { Message = "Libro registrado con éxito", Id = id });
            }
            catch (BusinessException ex)
            {
                // Aquí cumplimos con el mensaje específico solicitado en la prueba
                return BadRequest(new { Error = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, "Ocurrió un error inesperado.");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get() => Ok(await _libroService.ObtenerTodos());
    }
}
