using System.Collections.Generic;

namespace Portafolio.Models
{
    public class HomeIndexDTO
    {
        public IEnumerable<ProyectoDTO>? Proyectos { get; set; }
        public EjemploGUIDModel? EjemploGUID_1 { get; set; }
        public EjemploGUIDModel? EjemploGUID_2 { get; set; }
    }
}
