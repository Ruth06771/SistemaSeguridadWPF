using System;

namespace CD.DTOs
{
    public class PasesEspecialesDto
    {
        public int lPasesEspeciales_id { get; set; }
        public int lPersonas_id { get; set; }
        public int lLector_id { get; set; }
        public string lPasesEspeciales_motivo { get; set; } = string.Empty;
        public DateTime lPasesEspeciales_fecha_inicio { get; set; }
        public DateTime lPasesEspeciales_fecha_fin { get; set; }
        public bool lPasesEspeciales_estado { get; set; } = true;

        public PasesEspecialesDto() { }
    }
}