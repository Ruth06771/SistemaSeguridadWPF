namespace CD.DTOs
{
    public class MateriaDto
    {
        public int lMateria_id { get; set; }
        public string sMateria_codigo { get; set; } = string.Empty;
        public string sMateria_nombre { get; set; } = string.Empty;
        public bool sMateria_estado { get; set; } = true;

        public MateriaDto() { }
    }
}