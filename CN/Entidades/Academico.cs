using System;

namespace CN.Entidades
{
    public class Academico
    {
        public int GrupoId { get; }
        public int MateriaId { get; }
        public string NombreGrupo { get; }

        public Academico(int grupoId, int materiaId, string nombreGrupo)
        {
            if (grupoId <= 0)
                throw new ArgumentException("Debe seleccionar un grupo válido.", nameof(grupoId));

            if (materiaId <= 0)
                throw new ArgumentException("Debe seleccionar una materia válida.", nameof(materiaId));

            if (string.IsNullOrWhiteSpace(nombreGrupo))
                throw new ArgumentException("El nombre del grupo académico es obligatorio.", nameof(nombreGrupo));

            GrupoId = grupoId;
            MateriaId = materiaId;
            NombreGrupo = nombreGrupo.Trim(); //.Trim(): Elimina cualquier espacio en blanco innecesario al principio y al final del texto
        }
    }
}