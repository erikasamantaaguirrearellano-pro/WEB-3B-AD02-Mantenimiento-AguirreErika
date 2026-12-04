namespace MantenimientoAutomotriz.Models
{
    
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int Kilometraje { get; set; }
        public string Estado { get; set; } = EstadosMantenimiento.Pendiente;
        public string? Observaciones { get; set; }
    }

    public class MantenimientoDetalle : Mantenimiento
    {
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string TipoNombre { get; set; } = string.Empty;
    }
}
