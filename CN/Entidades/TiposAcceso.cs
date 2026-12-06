using System;

namespace CN.Entidades
{
    public class TiposAcceso
    {
        public int TipoRegistroId { get; }
        public string Nombre { get; }
        public bool Estado { get; }

        public TiposAcceso(int tipoRegistroId, string nombre, bool estado = true)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del tipo de acceso es obligatorio.", nameof(nombre));

            TipoRegistroId = tipoRegistroId;
            Nombre = nombre.Trim();
            Estado = estado;
        }
    }
}