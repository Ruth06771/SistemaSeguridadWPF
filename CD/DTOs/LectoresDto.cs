using System;

namespace CD.DTOs
{
    public class LectoresDto
    {
        public int lLector_id { get; set; }
        public int lArea_id { get; set; }
        public string sLector_codigo { get; set; } = string.Empty;
        public string sLector_ip { get; set; } = string.Empty;
        public string sLector_mac { get; set; } = string.Empty;
        public string sLector_tipo_acceso { get; set; } = string.Empty;
        public bool sLector_estado { get; set; } = true;
        public DateTime sLector_ultimo_ping { get; set; }

        public LectoresDto() { }
    }
}