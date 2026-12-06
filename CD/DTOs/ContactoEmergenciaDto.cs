namespace CD.DTOs
{
    public class ContactoEmergenciaDto
    {
        public int lContacto_emerg_id { get; set; }
        public int lPersonas_id { get; set; }
        public string sContacto_emerg_nm { get; set; } = string.Empty;
        public string sContacto_emerg_telefono { get; set; } = string.Empty;
        public string sContacto_emerg_relacion { get; set; } = string.Empty;
        public string sContacto_emerg_direccion { get; set; } = string.Empty;

        public ContactoEmergenciaDto() { }
    }
}