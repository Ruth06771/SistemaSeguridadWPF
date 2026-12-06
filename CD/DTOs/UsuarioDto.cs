namespace CD.DTOs
{
    public class UsuarioDto
    {
        public int lUsuarios_id { get; set; }
        public int lPersonas_id { get; set; }
        public int lPerfiles_id { get; set; }
        public string sUsuario_correo { get; set; } = string.Empty;
        public string sUsuario_password { get; set; } = string.Empty;
        public bool sUsuario_estado { get; set; } = true;

        public UsuarioDto() { }
    }
}