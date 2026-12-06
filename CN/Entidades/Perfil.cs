using System;

namespace CN.Entidades
{
    public class Perfil
    {
        public int PerfilId { get; }
        public string Nombre { get; }
        public bool Estado { get; }
        public string Descripcion { get; }

        public Perfil(int perfilId, string nombre, bool estado = true, string descripcion = "")
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del perfil es obligatorio.", nameof(nombre));

            PerfilId = perfilId;
            Nombre = nombre.Trim();
            Estado = estado;
            Descripcion = descripcion?.Trim() ?? string.Empty;
        }
    }
}