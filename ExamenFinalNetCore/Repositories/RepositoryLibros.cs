using ExamenFinalNetCore.Data;
using ExamenFinalNetCore.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamenFinalNetCore.Repositories
{
    public class RepositoryLibros
    {
        private LibrosContext context;
        public RepositoryLibros(LibrosContext context)
        {
            this.context = context;
        }

        public async Task<List<Generos>> GetGenerosAsync()
        {
            return await this.context.Generos.ToListAsync();
        }
        public async Task<List<Libros>> GetLibrosAsync()
        {
            return await this.context.Libros.ToListAsync();
        }
        public async Task<List<Libros>> GetLibrosByGeneroAsync(int idGenero)
        {
            return await this.context.Libros.Where(l => l.IdGenero == idGenero).ToListAsync();
        }
        public async Task<Libros> GetLibroAsync(int idLibro)
        {
            return await this.context.Libros.FindAsync(idLibro);
        }

        public async Task<Usuarios> LogInUserAsync(string username, int idUsuario)
        {
            Usuarios user = await this.context.Usuarios.FirstOrDefaultAsync(z => z.Nombre == username && z.IdUsuario == idUsuario);
            return user;
        }

        public async Task<Usuarios> GetUserByIdAsync(int idUser)
        {
            return await this.context.Usuarios.FindAsync(idUser);
        }

    }
}
