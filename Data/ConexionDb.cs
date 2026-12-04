using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Data
{
    public class ConexionDb
    {
        private readonly string _cadenaConexion;

        public ConexionDb(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("ConexionSql")
                ?? throw new InvalidOperationException(
                    "No se encontró la cadena de conexión 'ConexionSql' en appsettings.json.");
        }

        public SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);
    }
}
