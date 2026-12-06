using System;

namespace CN.Entidades
{
    public class LogSistemas
    {
        public int LogId { get; }
        public int UsuarioId { get; }
        public string Modulo { get; }
        public string Accion { get; }
        public string Detalle { get; }
        public string Origen { get; }
        public DateTime FechaOrigen { get; }

        public LogSistemas(
            int logId,
            int usuarioId,
            string modulo,
            string accion,
            string detalle = "",
            string origen = "WPF",
            DateTime fechaOrigen = default)
        {
            if (string.IsNullOrWhiteSpace(modulo))
                throw new ArgumentException("El módulo del log es obligatorio.", nameof(modulo));

            if (string.IsNullOrWhiteSpace(accion))
                throw new ArgumentException("La acción registrada en el log es obligatoria.", nameof(accion));

            LogId = logId;
            UsuarioId = usuarioId;
            Modulo = modulo.Trim();
            Accion = accion.Trim();
            Detalle = detalle?.Trim() ?? string.Empty;
            Origen = string.IsNullOrWhiteSpace(origen) ? "WPF" : origen.Trim();
            FechaOrigen = fechaOrigen == default ? DateTime.Now : fechaOrigen;
        }
    }
}