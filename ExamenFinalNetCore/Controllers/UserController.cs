using ExamenFinalNetCore.Extensions;
using ExamenFinalNetCore.Filters;
using ExamenFinalNetCore.Models;
using ExamenFinalNetCore.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExamenFinalNetCore.Controllers
{
    public class UserController : Controller
    {
        private RepositoryLibros repo;

        public UserController(RepositoryLibros repo)
        {
            this.repo = repo;
        }
        [AuthorizeUser]
        public async Task<IActionResult> Perfil()
        {
            // int idUser = int.Parse(this.HttpContext.User.FindFirst("ClaimId").Value);
            int id = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            Usuarios user = await this.repo.GetUserByIdAsync(id);
            return View(user);
        }
        [AuthorizeUser]
        public async Task<IActionResult> MisPedidos()
        {
            // int idUser = int.Parse(this.HttpContext.User.FindFirst("ClaimId").Value);
            int idUser = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            List<VistaPedidos> vistaPedidos = await this.repo.GetVistaPedidosUserAsync(idUser);
            //  Usuarios user = await this.repo.GetUserByIdAsync(id);

            return View(vistaPedidos);
        }


        public async Task<IActionResult> AddCarrito(int idLibro)
        {

            //ALMACENAMOS LO MINIMO...
            List<int> idsLibrosList;
            if (HttpContext.Session.GetObject<List<int>>
                ("IDSLIBROS") != null)
            {
                //RECUPERAMOS LA COLECCION
                idsLibrosList =
                    HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
            }
            else
            {
                //CREAMOS LA COLECCION
                idsLibrosList = new List<int>();
            }
            //ALMACENAMOS EL ID DEL EMPLEADO
            if (idLibro > 0)
            {
                idsLibrosList.Add(idLibro);
            }
            //ALMACENAMOS EN SESSION LOS DATOS
            HttpContext.Session.SetObject("IDSLIBROS", idsLibrosList);
            ViewData["MENSAJE"] = "Libros Carrito: "
                + idsLibrosList.Count;

            return RedirectToAction("Carrito");
        }

        public async Task<IActionResult> Carrito()
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsLibros =
                HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
            if (idsLibros == null)
            {
                ViewData["MENSAJE"] = "No hay libros en el carrito";
                return View();
            }
            List<Libros> libros = await this.repo.GetLibrosCarritoAsync(idsLibros);
            return View(libros);
        }
        [AuthorizeUser]
        public async Task<IActionResult> QuitarCarrito(int idLibro)
        {
            //RECUPERAMOS LA COLECCION DE SESSION
            List<int> idsLibros =
                HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
            if (idsLibros == null)
            {
                ViewData["MENSAJE"] = "No existen libros en Carrito";
                return View();
            }
            else
            {
                if (idLibro != null)
                {
                    idsLibros.Remove(idLibro);
                    if (idsLibros.Count == 0)
                    {
                        HttpContext.Session.Remove("IDSLIBROS");
                    }
                    HttpContext.Session.SetObject("IDSLIBROS", idsLibros);
                }

                return RedirectToAction("Carrito");
            }
        }

        [AuthorizeUser]

        public async Task<IActionResult> Comprar()
        {
            List<int> idsLibros =
             HttpContext.Session.GetObject<List<int>>("IDSLIBROS");
            int idUser = int.Parse(HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (idsLibros != null)
            {
                await this.repo.ComprarLibrosAsync(idsLibros, idUser);
                HttpContext.Session.Remove("IDSLIBROS");
            }

            return RedirectToAction("MisPedidos");
        }

    }
}
