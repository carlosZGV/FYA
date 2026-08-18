using IE_FYA_Blackboard.Dtos;
using IE_FYA_Blackboard.Models;
using IE_FYA_Blackboard.Repositories;

namespace IE_FYA_Blackboard.Services
{
    public class AuthService
    {
        private readonly UsuarioRepository _usuarioRepository;

        public AuthService(UsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Usuario?> ValidarCredenciales(LoginDto dto)
        {
            return await _usuarioRepository.ValidarLogin(dto.Username, dto.Password);
        }
    }
}
