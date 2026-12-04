using System.Diagnostics;
using MantenimientoAutomotriz.Models;
using MantenimientoAutomotriz.Servicios;
using MantenimientoAutomotriz.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace MantenimientoAutomotriz.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMantenimientoServicio _servicio;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IMantenimientoServicio servicio, ILogger<HomeController> logger)
        {
            _servicio = servicio;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var modelo = new InicioViewModel();

            try
            {
                var lista = await _servicio.ListarAsync();
                modelo.Total = lista.Count;
                modelo.Pendientes = lista.Count(m => m.Estado == EstadosMantenimiento.Pendiente);
                modelo.EnProceso = lista.Count(m => m.Estado == EstadosMantenimiento.EnProceso);
                modelo.Completados = lista.Count(m => m.Estado == EstadosMantenimiento.Completado);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "No se pudo leer la base de datos en la página de inicio.");
                modelo.ErrorBaseDatos =
                    "No se pudo conectar con la base de datos. Revise la cadena de conexión y ejecute el script SQL.";
            }

            return View(modelo);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
