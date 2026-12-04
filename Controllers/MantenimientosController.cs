using MantenimientoAutomotriz.Models;
using MantenimientoAutomotriz.Servicios;
using MantenimientoAutomotriz.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MantenimientoAutomotriz.Controllers
{
    
    public class MantenimientosController : Controller
    {
        private const string MensajeErrorBd =
            "No se pudo conectar con la base de datos. Verifique que SQL Server Express esté iniciado " +
            "y que se haya ejecutado el script MantenimientoAutomotrizDB.sql.";

        private readonly IMantenimientoServicio _servicio;
        private readonly ILogger<MantenimientosController> _logger;

        public MantenimientosController(IMantenimientoServicio servicio, ILogger<MantenimientosController> logger)
        {
            _servicio = servicio;
            _logger = logger;
        }

        // GET: /Mantenimientos
        public async Task<IActionResult> Index()
        {
            try
            {
                var lista = await _servicio.ListarAsync();
                return View(lista);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al listar los mantenimientos.");
                ViewBag.ErrorBaseDatos = MensajeErrorBd;
                return View(new List<MantenimientoDetalle>());
            }
        }

        // GET: /Mantenimientos/Create
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var ahora = DateTime.Now;
            var modelo = new MantenimientoFormViewModel
            {
                Fecha = DateTime.Today,
                Hora = new TimeSpan(ahora.Hour, ahora.Minute, 0),
                Estado = EstadosMantenimiento.Pendiente
            };

            if (!await CargarCatalogosAsync(modelo))
            {
                TempData["Error"] = MensajeErrorBd;
                return RedirectToAction(nameof(Index));
            }

            return View(modelo);
        }

        // POST: /Mantenimientos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MantenimientoFormViewModel modelo)
        {
            modelo.Id = 0;

            if (ModelState.IsValid)
            {
                try
                {
                    var resultado = await _servicio.RegistrarAsync(modelo.AEntidad(), modelo.Placa);
                    if (resultado.Exito)
                    {
                        TempData["Exito"] = resultado.Mensaje;
                        return RedirectToAction(nameof(Index));
                    }

                    AgregarErrores(resultado);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar el mantenimiento.");
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al guardar el mantenimiento en la base de datos.");
                }
            }

            // Si hay errores se vuelven a cargar los combobox desde la BD
            await CargarCatalogosAsync(modelo);
            return View(modelo);
        }

        // GET: /Mantenimientos/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var mantenimiento = await _servicio.ObtenerPorIdAsync(id);
                if (mantenimiento == null)
                {
                    TempData["Error"] = "El mantenimiento solicitado no existe.";
                    return RedirectToAction(nameof(Index));
                }

                var placa = await _servicio.ObtenerPlacaAsync(mantenimiento.IdVehiculo);
                var modelo = MantenimientoFormViewModel.DesdeEntidad(mantenimiento, placa);
                if (!await CargarCatalogosAsync(modelo))
                {
                    TempData["Error"] = MensajeErrorBd;
                    return RedirectToAction(nameof(Index));
                }

                return View(modelo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el mantenimiento {Id}.", id);
                TempData["Error"] = MensajeErrorBd;
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Mantenimientos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MantenimientoFormViewModel modelo)
        {
            if (id != modelo.Id)
            {
                TempData["Error"] = "El mantenimiento que intenta editar no coincide.";
                return RedirectToAction(nameof(Index));
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var resultado = await _servicio.ActualizarAsync(modelo.AEntidad(), modelo.Placa);
                    if (resultado.Exito)
                    {
                        TempData["Exito"] = resultado.Mensaje;
                        return RedirectToAction(nameof(Index));
                    }

                    AgregarErrores(resultado);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al actualizar el mantenimiento {Id}.", id);
                    ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar el mantenimiento en la base de datos.");
                }
            }

            await CargarCatalogosAsync(modelo);
            return View(modelo);
        }

        // POST: /Mantenimientos/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _servicio.EliminarAsync(id);
                TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el mantenimiento {Id}.", id);
                TempData["Error"] = "Ocurrió un error al eliminar el mantenimiento.";
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: /Mantenimientos/CambiarEstado
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string? estado)
        {
            try
            {
                var resultado = await _servicio.CambiarEstadoAsync(id, estado);
                TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar el estado del mantenimiento {Id}.", id);
                TempData["Error"] = "Ocurrió un error al cambiar el estado.";
            }

            return RedirectToAction(nameof(Index));
        }

        // ------------------------------------------------------------------
        // Métodos auxiliares
        // ------------------------------------------------------------------

        /// <summary>
        /// Carga el combobox de tipos de mantenimiento desde SQL Server y marca el valor actual.
        /// (La placa del vehículo ahora se escribe en un cuadro de texto.)
        /// Devuelve false si no se pudo leer la base de datos.
        /// </summary>
        private async Task<bool> CargarCatalogosAsync(MantenimientoFormViewModel modelo)
        {
            try
            {
                var tipos = await _servicio.ListarTiposAsync();

                modelo.TiposMantenimiento = tipos
                    .Select(t => new SelectListItem
                    {
                        Value = t.Id.ToString(),
                        Text = t.Nombre,
                        Selected = modelo.IdTipoMantenimiento == t.Id
                    })
                    .ToList();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar los catálogos.");
                ModelState.AddModelError(string.Empty, MensajeErrorBd);
                return false;
            }
        }

        private void AgregarErrores(ResultadoOperacion resultado)
        {
            foreach (var error in resultado.Errores)
            {
                ModelState.AddModelError(error.Key, error.Value);
            }

            if (resultado.Errores.Count == 0 || !string.IsNullOrEmpty(resultado.Mensaje))
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
            }
        }
    }
}
