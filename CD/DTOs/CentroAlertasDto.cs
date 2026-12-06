using System;

namespace CD.DTOs
{
    public class CentroAlertasDto
    {
        public int lCentroAlertas_id { get; set; }
        public int lArea_id { get; set; }
        public int lRegistro_accesos_id { get; set; }
        public DateTime sCentroAlertas_fecha_hora { get; set; }

        public CentroAlertasDto() { }
    }
}