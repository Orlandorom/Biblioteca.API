using Biblioteca.API.DTOs;
using Biblioteca.API.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AutoresController : ControllerBase
    {
        private readonly IAutorService _autorService;

        public AutoresController(IAutorService autorService)
        {
            _autorService = autorService;
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] AutorCreateDTO dto)
        {
            // La validación de campos obligatorios (Required) la hace .NET automáticamente por los DataAnnotations
            var nuevoAutor = await _autorService.RegistrarAutor(dto);
            return Ok(nuevoAutor);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var autores = await _autorService.ObtenerTodos();
            return Ok(autores);
        }

    }
}
