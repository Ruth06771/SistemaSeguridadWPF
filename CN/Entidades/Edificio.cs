using System;

namespace CN.Entidades
{
    public class Edificio
    {
        public int EdificioId { get; }
        public string Nombre { get; }
        public bool Estado { get; }
        public string Descripcion { get; }

        public Edificio(int edificioId, string nombre, bool estado = true, string descripcion = "")
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del edificio es obligatorio.", nameof(nombre));

            EdificioId = edificioId;
            Nombre = nombre.Trim();
            Estado = estado;
            Descripcion = descripcion?.Trim() ?? string.Empty;
        }
    }
}