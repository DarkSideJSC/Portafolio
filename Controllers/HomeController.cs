using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Portafolio.Models;
using Portafolio.Services;

namespace Portafolio.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IRepositorioProyectos repositorioProyectos;
        //private readonly IConfiguration configuration;

        //private readonly ServicioDelimitado servicioDelimitado;
        //private readonly ServicioUnico servicioUnico;
        //private readonly ServicioTransitorio servicioTransitorio;
        //private readonly ServicioDelimitado servicioDelimitado2;
        //private readonly ServicioUnico servicioUnico2;
        //private readonly ServicioTransitorio servicioTransitorio2;

        public HomeController(
            ILogger<HomeController> logger, // ek Ilogger es un mensaje predetermnado que nos ayuda a escribir mensajes de Log.
            IRepositorioProyectos repositorioProyectos
            //IConfiguration configuration

            //ServicioDelimitado servicioDelimitado,
            //ServicioTransitorio servicioTransitorio,
            //ServicioUnico servicioUnico,

            //ServicioDelimitado servicioDelimitado2,
            //ServicioTransitorio servicioTransitorio2,
            //ServicioUnico servicioUnico2
            )
        {
            _logger = logger;
            this.repositorioProyectos = repositorioProyectos;
            //this.configuration = configuration;
            //this.servicioDelimitado = servicioDelimitado;
            //this.servicioUnico = servicioUnico;
            //this.servicioTransitorio = servicioTransitorio;
            //this.servicioDelimitado2 = servicioDelimitado2;
            //this.servicioUnico2 = servicioUnico2;
            //this.servicioTransitorio2 = servicioTransitorio2;
        }

        public IActionResult Index() 
        {
            //var apellido = configuration.GetValue<string>("Apellido");
            //_logger.LogTrace("Este es un mensaje de Trace");
            //_logger.LogDebug("Este es un mensaje de  debug");
            //_logger.LogInformation("Este es un mensaje de Information");
            //_logger.LogWarning("Este es un mensaje de warning");
            //_logger.LogError("Este es un mensaje de error");
            //_logger.LogCritical("Este es un mensaje de critical" + apellido);
            //_logger.LogInformation("Este es un mensaje de Log"); // ILogger nos ayuda a mostrar mensajes de tipo, Crittical, Error, Warning, Information, Debug, Trace
            var proyectos = repositorioProyectos.ObtenerPoryectos().Take(3).ToList();
            //var guidViewModel = new EjemploGUIDModel()
            //{
            //    Delimitado = servicioDelimitado.ObtenerGuid,
            //    Transitorio = servicioTransitorio.ObtenerGuid,
            //    Unico = servicioUnico.ObtenerGuid
            //};
            //var guidViewModel2 = new EjemploGUIDModel()
            //{
            //    Delimitado = servicioDelimitado2.ObtenerGuid,
            //    Transitorio = servicioTransitorio2.ObtenerGuid,
            //    Unico = servicioUnico2.ObtenerGuid
            //};

            var modelo = new HomeIndexDTO() { 
                Proyectos = proyectos,
                //EjemploGUID_1 = guidViewModel,
                //EjemploGUID_2 = guidViewModel2

            }; //aqui pasamos el modelo con los Proyectos llenados
            return View(modelo);
        }
      
        public IActionResult Proyectos()
        {
            var proyectos = repositorioProyectos.ObtenerPoryectos();
            return View(proyectos);
        }
        [HttpGet]
        public IActionResult Contacto()
        {
            return View(); 
        }
        [HttpPost]
        public IActionResult Contacto(ContactoDTO contactoDTO)
        {
            return RedirectToAction("Gracias");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {                                        
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
