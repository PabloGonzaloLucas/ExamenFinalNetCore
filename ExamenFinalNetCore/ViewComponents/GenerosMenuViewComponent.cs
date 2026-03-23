using ExamenFinalNetCore.Models;
using ExamenFinalNetCore.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ExamenFinalNetCore.ViewComponents
{
    public class GenerosMenuViewComponent : ViewComponent
    {
        private RepositoryLibros repo;
        public GenerosMenuViewComponent(RepositoryLibros repo)
        {
            this.repo = repo;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<Generos> generos = await this.repo.GetGenerosAsync();
            return View(generos);
        }
    }
}
