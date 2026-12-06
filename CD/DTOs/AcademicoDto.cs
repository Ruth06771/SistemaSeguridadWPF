namespace CD.DTOs
{
    public class AcademicoDto
    {
        public int lGrupo_id { get; set; }
        public int lMateria_id { get; set; }
        public string sAcademico_nombre_grupo { get; set; } = string.Empty;

        public AcademicoDto() { }
    }
}