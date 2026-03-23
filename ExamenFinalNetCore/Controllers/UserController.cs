using ExamenFinalNetCore.Filters;
using ExamenFinalNetCore.Models;
using ExamenFinalNetCore.Repositories;
using Microsoft.AspNetCore.Mvc;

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
            int idUser = int.Parse(this.HttpContext.User.FindFirst("ClaimId").Value);
            Usuarios user = await this.repo.GetUserByIdAsync(idUser);
            return View(user);
        }


    }
}
