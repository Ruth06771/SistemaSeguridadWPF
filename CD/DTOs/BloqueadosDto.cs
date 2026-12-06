using System;

namespace CD.DTOs
{
    public class BloqueadosDto
    {
        public int lBloqueados_id { get; set; }
        public int lPersonas_id { get; set; }
        public DateTime sBloqueado_fecha_inicio { get; set; }
        public bool sBloqueado_estado { get; set; } = true;
        public string sBloqueado_motivo { get; set; } = string.Empty;
        public DateTime sBloqueado_fecha_fin { get; set; }

        public BloqueadosDto() { }
    }
}