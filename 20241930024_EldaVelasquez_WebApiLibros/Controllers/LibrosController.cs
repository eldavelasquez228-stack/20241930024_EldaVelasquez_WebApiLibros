using Microsoft.AspNetCore.Mvc;
using _20241930024_EldaVelasquez_WebApiLibros.Models;
using _20241930024_EldaVelasquez_WebApiLibros.Services.Application;

namespace _20241930024_EldaVelasquez_WebApiLibros.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrosController : ControllerBase
    {
        private readonly LibroAppService _appService;

        public LibrosController(LibroAppService appService)
        {
            _appService = appService;
        }

        [HttpGet]
        public IActionResult GetAll() => Ok(_appService.GetLibros());

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var libro = _appService.GetLibro(id);
            return libro == null ? NotFound() : Ok(libro);
        }

        [HttpPost]
        public IActionResult Create(Libro libro)
        {
            return _appService.AddLibro(libro) ? Ok("Libro agregado") : BadRequest("Datos inválidos");
        }

        [HttpPut]
        public IActionResult Update(Libro libro)
        {
            return _appService.UpdateLibro(libro) ? Ok("Libro actualizado") : NotFound("No se pudo actualizar");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return _appService.DeleteLibro(id) ? Ok("Libro eliminado") : NotFound("No encontrado");
        }
    }
}
