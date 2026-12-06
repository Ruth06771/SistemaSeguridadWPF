using System;

namespace CN.Entidades
{
    public class Modulo
    {
        public int ModuloId { get; }
        public string Nombre { get; }
        public bool Estado { get; }

        public Modulo(int moduloId, string nombre, bool estado = true)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del módulo es obligatorio.", nameof(nombre));

            ModuloId = moduloId;
            Nombre = nombre.Trim();
            Estado = estado;
        }
    }
}