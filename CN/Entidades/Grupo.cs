using System;

namespace CN.Entidades
{
    public class Grupo
    {
        public int GrupoId { get; }
        public string Descripcion { get; }
        public bool Estado { get; }
        public string TipoGrupo { get; }

        public Grupo(int grupoId, string descripcion, bool estado = true, string tipoGrupo = "")
        {
            if (string.IsNullOrWhiteSpace(descripcion))
                throw new ArgumentException("La descripción del grupo es obligatoria.", nameof(descripcion));

            if (string.IsNullOrWhiteSpace(tipoGrupo))
                throw new ArgumentException("El tipo de grupo es obligatorio.", nameof(tipoGrupo));

            GrupoId = grupoId;
            Descripcion = descripcion.Trim();
            Estado = estado;
            TipoGrupo = tipoGrupo.Trim();
        }
    }
}