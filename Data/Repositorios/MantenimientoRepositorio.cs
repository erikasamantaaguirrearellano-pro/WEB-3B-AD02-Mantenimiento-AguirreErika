using System.Data;
using MantenimientoAutomotriz.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Data.Repositorios
{
    public interface IMantenimientoRepositorio
    {
        Task<List<MantenimientoDetalle>> ListarAsync();
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<int> InsertarAsync(Mantenimiento mantenimiento);
        Task<bool> ActualizarAsync(Mantenimiento mantenimiento);
        Task<bool> EliminarAsync(int id);
        Task<bool> CambiarEstadoAsync(int id, string estado);
    }

    /// <summary>
    /// Operaciones CRUD de la tabla dbo.Mantenimientos con ADO.NET y consultas parametrizadas.
    /// </summary>
    public class MantenimientoRepositorio : IMantenimientoRepositorio
    {
        private readonly ConexionDb _conexion;

        public MantenimientoRepositorio(ConexionDb conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<MantenimientoDetalle>> ListarAsync()
        {
            const string sql = @"
                SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                       m.Kilometraje, m.Estado, m.Observaciones,
                       v.Placa, v.Marca, v.Modelo,
                       t.Nombre AS TipoNombre
                FROM dbo.Mantenimientos m
                INNER JOIN dbo.Vehiculos v          ON v.Id = m.IdVehiculo
                INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
                ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC;";

            var lista = new List<MantenimientoDetalle>();

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            await using var lector = await cmd.ExecuteReaderAsync();

            int iObs = lector.GetOrdinal("Observaciones");

            while (await lector.ReadAsync())
            {
                lista.Add(new MantenimientoDetalle
                {
                    Id = lector.GetInt32(lector.GetOrdinal("Id")),
                    IdVehiculo = lector.GetInt32(lector.GetOrdinal("IdVehiculo")),
                    IdTipoMantenimiento = lector.GetInt32(lector.GetOrdinal("IdTipoMantenimiento")),
                    Fecha = lector.GetDateTime(lector.GetOrdinal("Fecha")),
                    Hora = lector.GetTimeSpan(lector.GetOrdinal("Hora")),
                    Kilometraje = lector.GetInt32(lector.GetOrdinal("Kilometraje")),
                    Estado = lector.GetString(lector.GetOrdinal("Estado")),
                    Observaciones = lector.IsDBNull(iObs) ? null : lector.GetString(iObs),
                    Placa = lector.GetString(lector.GetOrdinal("Placa")),
                    Marca = lector.GetString(lector.GetOrdinal("Marca")),
                    Modelo = lector.GetString(lector.GetOrdinal("Modelo")),
                    TipoNombre = lector.GetString(lector.GetOrdinal("TipoNombre"))
                });
            }

            return lista;
        }

        public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
        {
            const string sql = @"
                SELECT Id, IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones
                FROM dbo.Mantenimientos
                WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            await using var lector = await cmd.ExecuteReaderAsync();

            if (!await lector.ReadAsync())
            {
                return null;
            }

            int iObs = lector.GetOrdinal("Observaciones");

            return new Mantenimiento
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                IdVehiculo = lector.GetInt32(lector.GetOrdinal("IdVehiculo")),
                IdTipoMantenimiento = lector.GetInt32(lector.GetOrdinal("IdTipoMantenimiento")),
                Fecha = lector.GetDateTime(lector.GetOrdinal("Fecha")),
                Hora = lector.GetTimeSpan(lector.GetOrdinal("Hora")),
                Kilometraje = lector.GetInt32(lector.GetOrdinal("Kilometraje")),
                Estado = lector.GetString(lector.GetOrdinal("Estado")),
                Observaciones = lector.IsDBNull(iObs) ? null : lector.GetString(iObs)
            };
        }

        public async Task<int> InsertarAsync(Mantenimiento m)
        {
            const string sql = @"
                INSERT INTO dbo.Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                OUTPUT INSERTED.Id
                VALUES
                    (@IdVehiculo, @IdTipoMantenimiento, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones);";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, m);

            var nuevoId = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(nuevoId);
        }

        public async Task<bool> ActualizarAsync(Mantenimiento m)
        {
            const string sql = @"
                UPDATE dbo.Mantenimientos
                SET IdVehiculo          = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipoMantenimiento,
                    Fecha               = @Fecha,
                    Hora                = @Hora,
                    Kilometraje         = @Kilometraje,
                    Estado              = @Estado,
                    Observaciones       = @Observaciones
                WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            AgregarParametros(cmd, m);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = m.Id;

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            const string sql = "DELETE FROM dbo.Mantenimientos WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string estado)
        {
            const string sql = "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = estado;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        /// <summary>Parámetros comunes de INSERT y UPDATE (evita inyección SQL).</summary>
        private static void AgregarParametros(SqlCommand cmd, Mantenimiento m)
        {
            cmd.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            cmd.Parameters.Add("@IdTipoMantenimiento", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            cmd.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
            cmd.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora;
            cmd.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            cmd.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = m.Estado;
            cmd.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 500).Value =
                (object?)m.Observaciones ?? DBNull.Value;
        }
    }
}
