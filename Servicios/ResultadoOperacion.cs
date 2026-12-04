namespace MantenimientoAutomotriz.Servicios
{
    /// <summary>
    /// Resultado que devuelve la capa de negocio al controlador:
    /// indica si la operación tuvo éxito, el mensaje y los errores por campo.
    /// </summary>
    public class ResultadoOperacion
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; } = string.Empty;
        public Dictionary<string, string> Errores { get; } = new();

        public static ResultadoOperacion Correcto(string mensaje) =>
            new ResultadoOperacion { Exito = true, Mensaje = mensaje };

        public static ResultadoOperacion Fallido(string mensaje) =>
            new ResultadoOperacion { Exito = false, Mensaje = mensaje };

        public static ResultadoOperacion ConErrores(Dictionary<string, string> errores)
        {
            var resultado = new ResultadoOperacion
            {
                Exito = false,
                Mensaje = "Revise los datos ingresados: hay campos con errores."
            };
            foreach (var error in errores)
            {
                resultado.Errores[error.Key] = error.Value;
            }
            return resultado;
        }
    }
}
