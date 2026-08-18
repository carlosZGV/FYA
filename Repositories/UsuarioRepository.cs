using IE_FYA_Blackboard.Data;
using IE_FYA_Blackboard.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace IE_FYA_Blackboard.Repositories
{
    public class UsuarioRepository
    {
        private readonly AppDbContext _appDbContext;

        public UsuarioRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Usuario?> ValidarLogin(string username, string password)
        {
            var pUsername = new SqlParameter("@p_Username", username);
            var pPassword = new SqlParameter("@p_Password", password);

            var usuario = await _appDbContext.Usuarios
                .AsNoTracking()
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password && u.Activo);

            return usuario;
        }
    }
}
