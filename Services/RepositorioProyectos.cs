using Portafolio.Models;
using System.Collections.Generic;

namespace Portafolio.Services
{
    public interface IRepositorioProyectos
    {
        List<ProyectoDTO> ObtenerPoryectos();
    }
    public class RepositorioProyectos: IRepositorioProyectos
    {
        public List<ProyectoDTO> ObtenerPoryectos()
        {
            return new List<ProyectoDTO>()
            {
                new ProyectoDTO
                {
                    Titulo= "Amazon",
                    Descripcion = "E-comerce realizado en ASP.NET Core",
                    Link = "https://amazon.com",
                    ImagenURL = "/imagenes/amazon.png"
                },
                  new ProyectoDTO
                {
                    Titulo= "New York Times",
                    Descripcion = "E-comerce realizado en React",
                    Link = "https://nytimes.com",
                    ImagenURL = "/imagenes/nyt.png"
                },
                    new ProyectoDTO
                {
                    Titulo= "Reddit",
                    Descripcion = "Red social",
                    Link = "https://reddit.com",
                    ImagenURL = "/imagenes/reddit.png"
                },
                      new ProyectoDTO
                {
                    Titulo= "Steam",
                    Descripcion = "Tienda en linea para comprar videojuegos",
                    Link = "https://store.steampower.com",
                    ImagenURL = "/imagenes/steam.png"
                }
            };
        }

    }
}
