using BaseDatos.Repositories;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using RouteAttribute = Microsoft.AspNetCore.Components.RouteAttribute;

namespace Api.Controllers;


[Route("api/[controller]")]

public class InstrumentosController : BaseApiController
{
    private readonly InstrumentosRepository repository;

        public InstrumentosController(InstrumentosRepository repository)
    {
        this.repository = repository;
    }

    [HttpGet]
     public async Task<IActionResult> ListarInstrumentos()
    {
        var instrumentos = await this.repository.ListarTodos();

        return Ok(instrumentos);
    }

    [HttpGet("{marca}")]
    public async Task<IActionResult> ListarInstrumentosPorMarca(string marca)
    {
        var instrumentos = await this.repository.ListarPorMarca(marca);

        return Ok(instrumentos); 
    }

}


