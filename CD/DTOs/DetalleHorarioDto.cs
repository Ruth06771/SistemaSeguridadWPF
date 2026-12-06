using System;

namespace CD.DTOs
{
    public class DetalleHorarioDto
    {
        public int lDetalleHorario_id { get; set; }
        public int lhorario_id { get; set; }
        public int lGrupo_id { get; set; }
        public string sDetalleHorario_dia { get; set; } = string.Empty;
        public TimeOnly sDetalleHorario_hora_inicio { get; set; }
        public TimeOnly sDetalleHorario_hora_fin { get; set; }

        public DetalleHorarioDto() { }
    }
}