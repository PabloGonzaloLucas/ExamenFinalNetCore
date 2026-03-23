using ExamenFinalNetCore.Models;
using ExamenFinalNetCore.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamenFinalNetCore.Controllers
{
    public class LibrosController : Controller
    {
        private RepositoryLibros repo;

        public LibrosController(RepositoryLibros repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index(int? idgenero)
        {
            List<Libros> libros;
            if (idgenero != null)
            {
                libros = await this.repo.GetLibrosByGeneroAsync(idgenero.Value);
            }
            else
            {
                libros = await this.repo.GetLibrosAsync();
            }
            return View(libros);
        }

        public async Task<IActionResult> Details(int idLibro)
        {
            Libros libro = await this.repo.GetLibroAsync(idLibro);
            return View(libro);
        }




    }
}
