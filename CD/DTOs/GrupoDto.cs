namespace CD.DTOs
{
    public class GrupoDto
    {
        public int lGrupo_id { get; set; }
        public string sGrupo_descripcion { get; set; } = string.Empty;
        public bool sGrupo_estado { get; set; } = true;
        public string sGrupo_tipo_grupo { get; set; } = string.Empty;

        public GrupoDto() { }
    }
}