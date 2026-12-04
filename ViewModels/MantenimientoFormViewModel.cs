using System.ComponentModel.DataAnnotations;
using MantenimientoAutomotriz.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MantenimientoAutomotriz.ViewModels
{
    
    public class MantenimientoFormViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Vehículo (placa)")]
        [Required(ErrorMessage = "Ingrese la placa del vehículo.")]
        [StringLength(10, ErrorMessage = "La placa no puede tener más de 10 caracteres.")]
        [RegularExpression(@"^\s*[A-Za-z]{3}-\d{3,4}\s*$",
            ErrorMessage = "La placa debe tener el formato ABC-1234 (3 letras, guion y 3 o 4 números).")]
        public string? Placa { get; set; }

        [Display(Name = "Tipo de mantenimiento")]
        [Required(ErrorMessage = "Seleccione un tipo de mantenimiento.")]
        public int? IdTipoMantenimiento { get; set; }

        [Display(Name = "Fecha")]
        [Required(ErrorMessage = "Ingrese la fecha del mantenimiento.")]
        public DateTime? Fecha { get; set; }

        [Display(Name = "Hora")]
        [Required(ErrorMessage = "Ingrese la hora del mantenimiento.")]
        public TimeSpan? Hora { get; set; }

        [Display(Name = "Kilometraje")]
        [Required(ErrorMessage = "Ingrese el kilometraje.")]
        [Range(0, 2000000, ErrorMessage = "El kilometraje debe estar entre 0 y 2.000.000 km (no puede ser negativo).")]
        public int? Kilometraje { get; set; }

        [Display(Name = "Estado")]
        [Required(ErrorMessage = "Seleccione el estado del mantenimiento.")]
        public string? Estado { get; set; }

        [Display(Name = "Observaciones")]
        [StringLength(500, ErrorMessage = "Las observaciones no pueden superar los 500 caracteres.")]
        public string? Observaciones { get; set; }

        [ValidateNever]
        public List<SelectListItem> TiposMantenimiento { get; set; } = new();

        public bool EsEdicion => Id > 0;

        
        public Mantenimiento AEntidad() => new Mantenimiento
        {
            Id = Id,
            IdVehiculo = 0,
            IdTipoMantenimiento = IdTipoMantenimiento ?? 0,
            Fecha = Fecha ?? DateTime.MinValue,
            Hora = Hora ?? TimeSpan.Zero,
            Kilometraje = Kilometraje ?? -1,
            Estado = Estado ?? string.Empty,
            Observaciones = Observaciones
        };

 
        public static MantenimientoFormViewModel DesdeEntidad(Mantenimiento m, string placa) => new MantenimientoFormViewModel
        {
            Id = m.Id,
            Placa = placa,
            IdTipoMantenimiento = m.IdTipoMantenimiento,
            Fecha = m.Fecha,
            Hora = m.Hora,
            Kilometraje = m.Kilometraje,
            Estado = m.Estado,
            Observaciones = m.Observaciones
        };
    }
}
