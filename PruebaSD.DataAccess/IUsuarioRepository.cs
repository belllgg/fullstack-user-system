using PruebaSD.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PruebaSD.DataAccess
{
    public interface IUsuarioRepository
    {
        Task<List<Usuario>> GetAllUsuarios();
    }
}