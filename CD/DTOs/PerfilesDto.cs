namespace CD.DTOs
{
    public class PerfilesDto
    {
        public int lPerfiles_id { get; set; }
        public string sPerfiles_nm { get; set; } = string.Empty;
        public bool sPerfiles_estado { get; set; } = true;
        public string sPerfiles_descripcion { get; set; } = string.Empty;

        public PerfilesDto() { }
    }
}