namespace MantenimientoAutomotriz.Models
{
    
    public static class EstadosMantenimiento
    {
        public const string Pendiente = "Pendiente";
        public const string EnProceso = "En proceso";
        public const string Completado = "Completado";
        public const string Cancelado = "Cancelado";

        public static readonly IReadOnlyList<string> Todos = new[] { Pendiente, EnProceso, Completado, Cancelado };

        public static bool EsValido(string? estado) => estado != null && Todos.Contains(estado);

        
        public static string ClaseCss(string estado) => estado switch
        {
            Pendiente => "estado-pendiente",
            EnProceso => "estado-proceso",
            Completado => "estado-completado",
            Cancelado => "estado-cancelado",
            _ => "estado-pendiente"
        };

        public static string Icono(string estado) => estado switch
        {
            Pendiente => "bi-hourglass-split",
            EnProceso => "bi-gear-fill",
            Completado => "bi-check-circle-fill",
            Cancelado => "bi-x-circle-fill",
            _ => "bi-circle"
        };
    }
}
