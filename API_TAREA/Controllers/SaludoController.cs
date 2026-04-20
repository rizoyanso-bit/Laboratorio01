using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace API_TAREA.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SaludoController : ControllerBase
    {
        //Este array contiene los nombre de los integrantes
        private static readonly string[] Integrantes =
        {
            "Yanso R.", "Carlos R.", "Jonathan Z.", "Gabino U."
        };

        [HttpGet(Name = "Saludo")]
        public ActionResult<Saludo> EnviarSaludo()
        {
            //Creamos una instacia de la clase "Saludo"
            var SaludoMensaje = new Saludo();
            SaludoMensaje.Estudiantes = Integrantes;
            // La serialización a JSON la realiza automáticamente ASP.NET Core,
            // por tanto devolvemos el objeto Saludo en lugar de una cadena.
            return Ok(SaludoMensaje);
        }
    }
}
