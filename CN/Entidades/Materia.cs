using System;

namespace CN.Entidades
{
    public class Materia
    {
        public int MateriaId { get; }
        public string Codigo { get; }
        public string Nombre { get; }
        public bool Estado { get; }

        public Materia(int materiaId, string codigo, string nombre, bool estado = true)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código de la materia es obligatorio.", nameof(codigo));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la materia es obligatorio.", nameof(nombre));

            MateriaId = materiaId;
            Codigo = codigo.Trim();
            Nombre = nombre.Trim();
            Estado = estado;
        }
    }
}