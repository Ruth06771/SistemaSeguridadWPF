namespace CD.DTOs
{
    public class ModulosDto
    {
        public int lModulo_id { get; set; }
        public string sModulo_nm { get; set; } = string.Empty;
        public bool sModulo_estado { get; set; } = true;

        public ModulosDto() { }
    }
}