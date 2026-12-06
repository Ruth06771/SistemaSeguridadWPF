namespace CD.DTOs
{
    public class TiposAccesoDto
    {
        public int lTRegistro_id { get; set; }
        public string sTRegistro_nombre { get; set; } = string.Empty;
        public bool sTRegistro_estado { get; set; } = true;

        public TiposAccesoDto() { }
    }
}