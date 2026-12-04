using System.Text.RegularExpressions;
using MantenimientoAutomotriz.Data.Repositorios;
using MantenimientoAutomotriz.Models;
using Microsoft.Data.SqlClient;

namespace MantenimientoAutomotriz.Servicios
{
    public interface IMantenimientoServicio
    {
        Task<List<MantenimientoDetalle>> ListarAsync();
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);
        Task<List<Vehiculo>> ListarVehiculosAsync();
        Task<List<TipoMantenimiento>> ListarTiposAsync();
        Task<string> ObtenerPlacaAsync(int idVehiculo);
        Task<ResultadoOperacion> RegistrarAsync(Mantenimiento mantenimiento, string? placa);
        Task<ResultadoOperacion> ActualizarAsync(Mantenimiento mantenimiento, string? placa);
        Task<ResultadoOperacion> EliminarAsync(int id);
        Task<ResultadoOperacion> CambiarEstadoAsync(int id, string? estado);
    }

    /// <summary>
    /// Capa de negocio: aplica las reglas y validaciones en el servidor
    /// y coordina las operaciones de los repositorios.
    /// </summary>
    public class MantenimientoServicio : IMantenimientoServicio
    {
        public const int KilometrajeMaximo = 2000000;
        public const int LongitudMaximaObservaciones = 500;

        // Formato de placa: 3 letras, guion y 3 o 4 números (ej.: PBA-1234)
        private static readonly Regex FormatoPlaca = new Regex(@"^[A-Z]{3}-\d{3,4}$");

        private readonly IMantenimientoRepositorio _mantenimientos;
        private readonly IVehiculoRepositorio _vehiculos;
        private readonly ITipoMantenimientoRepositorio _tipos;

        public MantenimientoServicio(
            IMantenimientoRepositorio mantenimientos,
            IVehiculoRepositorio vehiculos,
            ITipoMantenimientoRepositorio tipos)
        {
            _mantenimientos = mantenimientos;
            _vehiculos = vehiculos;
            _tipos = tipos;
        }

        public Task<List<MantenimientoDetalle>> ListarAsync() => _mantenimientos.ListarAsync();

        public Task<Mantenimiento?> ObtenerPorIdAsync(int id) => _mantenimientos.ObtenerPorIdAsync(id);

        public Task<List<Vehiculo>> ListarVehiculosAsync() => _vehiculos.ListarAsync();

        public Task<List<TipoMantenimiento>> ListarTiposAsync() => _tipos.ListarAsync();

        public async Task<string> ObtenerPlacaAsync(int idVehiculo)
        {
            var vehiculos = await _vehiculos.ListarAsync();
            var vehiculo = vehiculos.FirstOrDefault(v => v.Id == idVehiculo);
            return vehiculo?.Placa ?? string.Empty;
        }

        public async Task<ResultadoOperacion> RegistrarAsync(Mantenimiento mantenimiento, string? placa)
        {
            Normalizar(mantenimiento);
            placa = NormalizarPlaca(placa);

            var errores = await ValidarAsync(mantenimiento, placa);
            if (errores.Count > 0)
            {
                return ResultadoOperacion.ConErrores(errores);
            }

            mantenimiento.IdVehiculo = await ObtenerOCrearVehiculoAsync(placa, mantenimiento.Kilometraje);

            await _mantenimientos.InsertarAsync(mantenimiento);
            return ResultadoOperacion.Correcto("El mantenimiento se registró correctamente.");
        }

        public async Task<ResultadoOperacion> ActualizarAsync(Mantenimiento mantenimiento, string? placa)
        {
            if (mantenimiento.Id <= 0)
            {
                return ResultadoOperacion.Fallido("El mantenimiento que intenta editar no es válido.");
            }

            Normalizar(mantenimiento);
            placa = NormalizarPlaca(placa);

            var errores = await ValidarAsync(mantenimiento, placa);
            if (errores.Count > 0)
            {
                return ResultadoOperacion.ConErrores(errores);
            }

            mantenimiento.IdVehiculo = await ObtenerOCrearVehiculoAsync(placa, mantenimiento.Kilometraje);

            bool actualizado = await _mantenimientos.ActualizarAsync(mantenimiento);
            return actualizado
                ? ResultadoOperacion.Correcto("El mantenimiento se actualizó correctamente.")
                : ResultadoOperacion.Fallido("El mantenimiento ya no existe en la base de datos.");
        }

        public async Task<ResultadoOperacion> EliminarAsync(int id)
        {
            if (id <= 0)
            {
                return ResultadoOperacion.Fallido("El identificador del mantenimiento no es válido.");
            }

            bool eliminado = await _mantenimientos.EliminarAsync(id);
            return eliminado
                ? ResultadoOperacion.Correcto("El mantenimiento se eliminó correctamente.")
                : ResultadoOperacion.Fallido("No se encontró el mantenimiento que desea eliminar.");
        }

        public async Task<ResultadoOperacion> CambiarEstadoAsync(int id, string? estado)
        {
            if (id <= 0)
            {
                return ResultadoOperacion.Fallido("El identificador del mantenimiento no es válido.");
            }

            if (!EstadosMantenimiento.EsValido(estado))
            {
                return ResultadoOperacion.Fallido("El estado seleccionado no es válido.");
            }

            bool cambiado = await _mantenimientos.CambiarEstadoAsync(id, estado!);
            return cambiado
                ? ResultadoOperacion.Correcto($"El estado se cambió a \"{estado}\".")
                : ResultadoOperacion.Fallido("No se encontró el mantenimiento.");
        }

        // ------------------------------------------------------------------
        // Reglas de negocio
        // ------------------------------------------------------------------

        private static void Normalizar(Mantenimiento m)
        {
            m.Observaciones = string.IsNullOrWhiteSpace(m.Observaciones) ? null : m.Observaciones.Trim();
            m.Estado = (m.Estado ?? string.Empty).Trim();
            m.Fecha = m.Fecha.Date;
            // La hora se guarda sin segundos
            m.Hora = new TimeSpan(m.Hora.Hours, m.Hora.Minutes, 0);
        }

        /// <summary>La placa se guarda sin espacios y en mayúsculas (ej.: pba-1234 → PBA-1234).</summary>
        private static string NormalizarPlaca(string? placa)
        {
            return (placa ?? string.Empty).Trim().ToUpperInvariant();
        }

        /// <summary>
        /// Si la placa ya está registrada devuelve el Id de ese vehículo.
        /// Si no existe, registra un vehículo nuevo con esa placa y devuelve su Id.
        /// </summary>
        private async Task<int> ObtenerOCrearVehiculoAsync(string placa, int kilometraje)
        {
            var existente = await _vehiculos.ObtenerPorPlacaAsync(placa);
            if (existente != null)
            {
                return existente.Id;
            }

            var nuevo = new Vehiculo
            {
                Placa = placa,
                Marca = "Sin registrar",
                Modelo = string.Empty,
                Anio = DateTime.Today.Year,
                Kilometraje = kilometraje
            };

            try
            {
                return await _vehiculos.InsertarAsync(nuevo);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                // Otra persona registró la misma placa al mismo tiempo: se usa ese vehículo
                var registrado = await _vehiculos.ObtenerPorPlacaAsync(placa);
                if (registrado == null)
                {
                    throw;
                }
                return registrado.Id;
            }
        }

        private async Task<Dictionary<string, string>> ValidarAsync(Mantenimiento m, string placa)
        {
            var errores = new Dictionary<string, string>();

            // Placa escrita por el usuario
            if (string.IsNullOrEmpty(placa))
            {
                errores["Placa"] = "Ingrese la placa del vehículo.";
            }
            else if (!FormatoPlaca.IsMatch(placa))
            {
                errores["Placa"] = "La placa debe tener el formato ABC-1234 (3 letras, guion y 3 o 4 números).";
            }

            // Clave foránea del tipo: debe existir en la base de datos
            if (m.IdTipoMantenimiento <= 0 || !await _tipos.ExisteAsync(m.IdTipoMantenimiento))
            {
                errores["IdTipoMantenimiento"] = "El tipo de mantenimiento seleccionado no existe en la base de datos.";
            }

            // Fecha: entre el año 2000 y como máximo un año hacia el futuro
            var fechaMinima = new DateTime(2000, 1, 1);
            var fechaMaxima = DateTime.Today.AddYears(1);
            if (m.Fecha < fechaMinima || m.Fecha > fechaMaxima)
            {
                errores["Fecha"] = $"La fecha debe estar entre {fechaMinima:dd/MM/yyyy} y {fechaMaxima:dd/MM/yyyy}.";
            }

            // Hora: rango de un día
            if (m.Hora < TimeSpan.Zero || m.Hora >= TimeSpan.FromHours(24))
            {
                errores["Hora"] = "La hora ingresada no es válida.";
            }

            // Kilometraje no negativo
            if (m.Kilometraje < 0)
            {
                errores["Kilometraje"] = "El kilometraje no puede ser negativo.";
            }
            else if (m.Kilometraje > KilometrajeMaximo)
            {
                errores["Kilometraje"] = $"El kilometraje no puede superar {KilometrajeMaximo:N0} km.";
            }

            // Estado permitido
            if (!EstadosMantenimiento.EsValido(m.Estado))
            {
                errores["Estado"] = "Seleccione un estado válido.";
            }

            // Observaciones
            if (m.Observaciones != null && m.Observaciones.Length > LongitudMaximaObservaciones)
            {
                errores["Observaciones"] = $"Las observaciones no pueden superar los {LongitudMaximaObservaciones} caracteres.";
            }

            return errores;
        }
    }
}
