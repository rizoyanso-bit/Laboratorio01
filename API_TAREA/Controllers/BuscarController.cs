using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace API_TAREA.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BuscarController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get(string termino, string categoria)
        {
            return Ok(new
            {
                termino = string.IsNullOrEmpty(termino) ? "Nada" : termino,
                categoria = string.IsNullOrEmpty(categoria) ? "Nada" : categoria
            });
        }
    }
}
