using System;

namespace CN.Entidades
{
    public class Usuarios
    {
        public int UsuarioId { get; }
        public int PersonaId { get; }
        public int PerfilId { get; }
        public string Correo { get; }
        public string Password { get; }
        public bool Estado { get; }

        public Usuarios(int usuarioId, int personaId, int perfilId, string correo, string password, bool estado = true)
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe seleccionar una persona válida.", nameof(personaId));

            if (perfilId <= 0)
                throw new ArgumentException("Debe asignar un perfil válido.", nameof(perfilId));

            if (string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("El correo electrónico es obligatorio.", nameof(correo));

            if (!correo.Contains("@"))
                throw new ArgumentException("El formato del correo electrónico no es válido.", nameof(correo));

            if (string.IsNullOrWhiteSpace(password) && usuarioId == 0)
                throw new ArgumentException("La contraseña es obligatoria para registrar un usuario.", nameof(password));

            UsuarioId = usuarioId;
            PersonaId = personaId;
            PerfilId = perfilId;
            Correo = correo.Trim();
            Password = password ?? string.Empty;
            Estado = estado;
        }
    }
}