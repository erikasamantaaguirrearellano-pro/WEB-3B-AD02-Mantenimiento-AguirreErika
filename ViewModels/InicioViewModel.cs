namespace MantenimientoAutomotriz.ViewModels
{
    public class InicioViewModel
    {
        public int Total { get; set; }
        public int Pendientes { get; set; }
        public int EnProceso { get; set; }
        public int Completados { get; set; }
        public string? ErrorBaseDatos { get; set; }
    }
}
