using System.Data;
using MantenimientoAutomotriz.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Data.Repositorios
{
    public interface IVehiculoRepositorio
    {
        Task<List<Vehiculo>> ListarAsync();
        Task<bool> ExisteAsync(int id);
        Task<Vehiculo?> ObtenerPorPlacaAsync(string placa);
        Task<int> InsertarAsync(Vehiculo vehiculo);
    }

    /// <summary>Acceso a la tabla dbo.Vehiculos con ADO.NET.</summary>
    public class VehiculoRepositorio : IVehiculoRepositorio
    {
        private readonly ConexionDb _conexion;

        public VehiculoRepositorio(ConexionDb conexion)
        {
            _conexion = conexion;
        }

        public async Task<List<Vehiculo>> ListarAsync()
        {
            const string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                                 FROM dbo.Vehiculos
                                 ORDER BY Placa;";

            var lista = new List<Vehiculo>();

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            await using var lector = await cmd.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                lista.Add(LeerVehiculo(lector));
            }

            return lista;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Vehiculos WHERE Id = @Id;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            var resultado = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(resultado) > 0;
        }

        /// <summary>Busca un vehículo por su placa. Devuelve null si no existe.</summary>
        public async Task<Vehiculo?> ObtenerPorPlacaAsync(string placa)
        {
            const string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                                 FROM dbo.Vehiculos
                                 WHERE Placa = @Placa;";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Placa", SqlDbType.NVarChar, 10).Value = placa;
            await using var lector = await cmd.ExecuteReaderAsync();

            if (await lector.ReadAsync())
            {
                return LeerVehiculo(lector);
            }

            return null;
        }

        /// <summary>Registra un vehículo nuevo y devuelve su Id.</summary>
        public async Task<int> InsertarAsync(Vehiculo vehiculo)
        {
            const string sql = @"INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
                                 VALUES (@Placa, @Marca, @Modelo, @Anio, @Kilometraje);
                                 SELECT CAST(SCOPE_IDENTITY() AS INT);";

            await using var cn = _conexion.CrearConexion();
            await cn.OpenAsync();
            await using var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.Add("@Placa", SqlDbType.NVarChar, 10).Value = vehiculo.Placa;
            cmd.Parameters.Add("@Marca", SqlDbType.NVarChar, 50).Value = vehiculo.Marca;
            cmd.Parameters.Add("@Modelo", SqlDbType.NVarChar, 50).Value = vehiculo.Modelo;
            cmd.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
            cmd.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = vehiculo.Kilometraje;

            var resultado = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(resultado);
        }

        private static Vehiculo LeerVehiculo(SqlDataReader lector)
        {
            return new Vehiculo
            {
                Id = lector.GetInt32(lector.GetOrdinal("Id")),
                Placa = lector.GetString(lector.GetOrdinal("Placa")),
                Marca = lector.GetString(lector.GetOrdinal("Marca")),
                Modelo = lector.GetString(lector.GetOrdinal("Modelo")),
                Anio = lector.GetInt32(lector.GetOrdinal("Anio")),
                Kilometraje = lector.GetInt32(lector.GetOrdinal("Kilometraje"))
            };
        }
    }
}
