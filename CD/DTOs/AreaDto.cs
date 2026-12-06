namespace CD.DTOs
{
    public class AreaDto
    {
        public int lArea_id { get; set; }
        public int lPisos_id { get; set; }
        public string sArea_nombre { get; set; } = string.Empty;
        public int sArea_capacidad_maxima { get; set; }
        public bool sArea_estado { get; set; } = true;
        public string sArea_codigo_aula { get; set; } = string.Empty;

        public AreaDto() { }
    }
}