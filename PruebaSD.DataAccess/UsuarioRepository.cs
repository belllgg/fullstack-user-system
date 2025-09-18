using Microsoft.Data.SqlClient;
using PruebaSD.Entities;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace PruebaSD.DataAccess
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Usuario>> GetAllUsuarios()
        {
            var usuarios = new List<Usuario>();

            using (var connection = new SqlConnection(_connectionString))
            {
                var query = "SELECT Id, Nombre, Apellido, Email, FechaNacimiento, Activo FROM Usuario";
                var command = new SqlCommand(query, connection);

                await connection.OpenAsync();
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        usuarios.Add(new Usuario
                        {
                            Id = reader.GetInt32("Id"),
                            Nombre = reader.GetString("Nombre"),
                            Apellido = reader.GetString("Apellido"),
                            Email = reader.GetString("Email"),
                            FechaNacimiento = reader.GetDateTime("FechaNacimiento"),
                            Activo = reader.GetBoolean("Activo")
                        });
                    }
                }
            }

            return usuarios;
        }
    }
}