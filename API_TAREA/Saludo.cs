using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace API_TAREA
{
    public class Saludo 
    {
        public string mensaje { get; set; } = "¡Hola desde el backend de la Casimiro Sotelo";

        public string[] Estudiantes { get; set; } 

        public string universidad { get; set; } = "UNCSM";

        public string unidad { get; set; } = "Unidad II: Herramientas para el desarollo Web";
    }
}
