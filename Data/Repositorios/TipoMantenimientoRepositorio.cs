using System.Data;
using MantenimientoAutomotriz.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Data.Repositorios
{
    public interface ITipoMantenimientoRepositorio
    {
        Task<List<TipoMantenimiento>> ListarAsync();
        Task<bool> ExisteAsync(int id);
    }

    /// <summary>Acceso a la tabla dbo.TiposMantenimiento con ADO.NET.</summary>
    public class TipoMantenimientoRepositorio : ITipoMantenimientoRepositorio
    {
        private readonly ConexionDb _conexion;

        public TipoMantenimientoRepositorio(ConexionDb conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<TipoMantenimiento>> ListarAsync()
        {
            const string sql = @"SELECT Id, Nombre, Descripcion
                                 FROM dbo.TiposMantenimiento
                                 ORDER BY Nombre;";

            var lista = new List<TipoMantenimiento>();

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            await using var lector = await cmd.ExecuteReaderAsync();

            int iDescripcion = lector.GetOrdinal("Descripcion");

            while (await lector.ReadAsync())
            {
                lista.Add(new TipoMantenimiento
                {
                    Id = lector.GetInt32(lector.GetOrdinal("Id")),
                    Nombre = lector.GetString(lector.GetOrdinal("Nombre")),
                    Descripcion = lector.IsDBNull(iDescripcion) ? null : lector.GetString(iDescripcion)
                });
            }

            return lista;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.TiposMantenimiento WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            var resultado = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }
    }
}
