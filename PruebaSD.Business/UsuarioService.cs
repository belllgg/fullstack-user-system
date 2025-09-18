using PruebaSD.DataAccess;
using PruebaSD.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PruebaSD.Business
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<List<Usuario>> GetUsuarios()
        {
            return await _usuarioRepository.GetAllUsuarios();
        }
    }
}