using System;

namespace CD.DTOs
{
    public class PersonaDto
    {
        public int lPersonas_id { get; set; }
        public string sPersonas_nm { get; set; } = string.Empty;
        public string sPersonas_aps { get; set; } = string.Empty;
        public DateOnly sPersonas_fecha_nacimiento { get; set; }
        public string sPersonas_correo { get; set; } = string.Empty;
        public string sPersonas_telefono { get; set; } = string.Empty;
        public string sPersonas_numero_carnet { get; set; } = string.Empty;
        public string sPersonas_sexo { get; set; } = string.Empty;
        public string sPersonas_tipo_sangre { get; set; } = string.Empty;
        public bool sPersonas_estado { get; set; } = true;
        public DateTime sPersonas_fecha_registro { get; set; }
        public string sPersonas_direccion { get; set; } = string.Empty;
        public string sPersonas_tipo_persona { get; set; } = string.Empty;
        public string sTarjetas_uid { get; set; } = string.Empty;
        public string sTarjetas_pin { get; set; } = string.Empty;
        public bool sTarjetas_estado { get; set; }

        public PersonaDto() { }
    }
}