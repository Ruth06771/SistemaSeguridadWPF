namespace CD.DTOs
{
    public class PisosDto
    {
        public int lPisos_id { get; set; }
        public int lEdificio_id { get; set; }
        public string sPiso_nombre { get; set; } = string.Empty;
        public string sPiso_codigo_corto { get; set; } = string.Empty;

        public PisosDto() { }
    }
}