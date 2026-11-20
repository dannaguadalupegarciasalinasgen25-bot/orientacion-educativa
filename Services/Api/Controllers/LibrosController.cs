using BaseDatos.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers; 
[Route("libros")]
    public class LibrosController : BaseApiController
    {
        private readonly LibrosRepository repository;

        public LibrosController(LibrosRepository repository)
        {
            this.repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> ListarLibros()
        {
            var libros = await this.repository.ListarTodos();
            return Ok(libros);
        }

        [HttpGet("{isbn}")]
        public async Task<IActionResult> ObtenerDatosLibro(string isbn)
        {
            var libro = await this.repository.ObtenerLibroPorISBN(isbn);
            if (libro == null)
            {
                return NotFound($"No existe un libro con ISBN {isbn}");
            }

            return Ok(libro);
        }
    }