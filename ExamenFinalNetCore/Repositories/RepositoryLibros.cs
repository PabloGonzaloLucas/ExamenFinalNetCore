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

        public async Task<Usuarios> LogInUserAsync(string username, string password)
        {
            Usuarios user = await this.context.Usuarios.FirstOrDefaultAsync(z => z.Nombre == username && z.Pass == password);
            return user;
        }

        public async Task<Usuarios> GetUserByIdAsync(int idUser)
        {
            return await this.context.Usuarios.FindAsync(idUser);
        }

        public async Task<int> FindIdUserAsync(string username)
        {
            Usuarios user = await this.context.Usuarios.Where(u => u.Nombre == username).FirstOrDefaultAsync();
            return user.IdUsuario;
        }

        public async Task<List<VistaPedidos>> GetVistaPedidosUserAsync(int idUser)
        {
            return await this.context.VwPedidos.Where(v => Convert.ToInt32(v.IdUsuario) == Convert.ToInt64(idUser)).ToListAsync();
        }

        public async Task<List<Libros>> GetLibrosCarritoAsync(List<int> idsLibros)
        {

            var consulta = from datos in this.context.Libros
                           where idsLibros.Contains(datos.IdLibro)
                           select datos;
            return await consulta.ToListAsync();
        }

        public async Task ComprarLibrosAsync(List<int> idsLibros, int idUser)
        {
            int idFactura = await this.GetMaxIdFacturaAsync() + 1;
            foreach (int id in idsLibros)
            {
                Pedido pedido = new Pedido();
                pedido.IdPedido = await this.GetMaxIdPedidoAsync() + 1;
                pedido.Cantidad = 1;
                pedido.Fecha = DateTime.Now;
                pedido.IdFactura = idFactura;
                pedido.IdUsuario = idUser;
                pedido.IdLibro = id;
                this.context.Pedidos.Add(pedido);
                await this.context.SaveChangesAsync();
            }
        }

        private async Task<int> GetMaxIdPedidoAsync()
        {
            return await this.context.Pedidos.MaxAsync(p => p.IdPedido);
        }
        private async Task<int> GetMaxIdFacturaAsync()
        {
            return await this.context.Pedidos.MaxAsync(p => p.IdFactura);
        }


    }
}
