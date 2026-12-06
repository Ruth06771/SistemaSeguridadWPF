using System;

namespace CD.DTOs
{
    public class LogsSistemaDto
    {
        public int lLog_id { get; set; }
        public int lUsuarios_id { get; set; }
        public string sLog_modulo { get; set; } = string.Empty;
        public string sLog_accion { get; set; } = string.Empty;
        public string sLog_detalle { get; set; } = string.Empty;
        public string sLog_origen { get; set; } = string.Empty;
        public DateTime sLog_fecha_origen { get; set; }

        public LogsSistemaDto() { }
    }
}