using System;

namespace CD.DTOs
{
    public class GrupoDetalleDto
    {
        public int lGrupoDetalle_id { get; set; }
        public int lPersonas_id { get; set; }
        public int lGrupo_id { get; set; }
        public DateTime sGrupoDetalle_fecha { get; set; }
        public string sGrupoDetalle_tipo { get; set; } = string.Empty;
        public string sGrupoDetalle_estado { get; set; } = string.Empty;

        public GrupoDetalleDto() { }
    }
}