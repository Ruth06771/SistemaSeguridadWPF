using System;

namespace CN.Entidades
{
    public class Pisos
    {
        public int PisoId { get; }
        public int EdificioId { get; }
        public string Nombre { get; }
        public string CodigoCorto { get; }

        public Pisos(int pisoId, int edificioId, string nombre, string codigoCorto = "")
        {
            if (edificioId <= 0)
                throw new ArgumentException("Debe seleccionar un edificio válido.", nameof(edificioId));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del piso es obligatorio.", nameof(nombre));

            PisoId = pisoId;
            EdificioId = edificioId;
            Nombre = nombre.Trim();
            CodigoCorto = codigoCorto?.Trim() ?? string.Empty;
        }
    }
}