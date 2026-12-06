namespace CD.DTOs
{
    public class EdificioDto
    {
        public int lEdificio_id { get; set; }
        public string sEdificio_nombre { get; set; } = string.Empty;
        public bool sEdificio_estado { get; set; } = true;
        public string sEdificio_descripcion { get; set; } = string.Empty;

        public EdificioDto() { }
    }
}