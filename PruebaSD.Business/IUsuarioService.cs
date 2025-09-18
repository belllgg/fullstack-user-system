using PruebaSD.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PruebaSD.Business
{
    public interface IUsuarioService
    {
        Task<List<Usuario>> GetUsuarios();
    }
}