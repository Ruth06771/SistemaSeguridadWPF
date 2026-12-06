using System;

namespace CN.Entidades
{
    public class Externo
    {
        public int GrupoId { get; }
        public string Nombre { get; }

        public Externo(int grupoId, string nombre)
        {
            if (grupoId <= 0)
                throw new ArgumentException("Debe seleccionar un grupo válido.", nameof(grupoId));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del grupo externo es obligatorio.", nameof(nombre));

            GrupoId = grupoId;
            Nombre = nombre.Trim();
        }
    }
}