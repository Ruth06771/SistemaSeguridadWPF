using System;

namespace CN.Entidades
{
    public class Area
    {
        public int AreaId { get; }
        public int PisoId { get; }
        public string Nombre { get; }
        public int CapacidadMaxima { get; }
        public bool Estado { get; }
        public string CodigoAula { get; }


        public Area(
            int areaId,
            int pisoId,
            string nombre,
            int capacidadMaxima,
            bool estado = true,
            string codigoAula = "",
            bool permitirCapacidadCero = false)
        {
            if (pisoId <= 0)
                throw new ArgumentException(
                    "Debe seleccionar un piso válido.", nameof(pisoId));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException(
                    "El nombre del área es obligatorio.", nameof(nombre));

            // Solo permitimos cero cuando recuperamos datos antiguos.
            if (capacidadMaxima < 0 ||
                (capacidadMaxima == 0 && !permitirCapacidadCero))
                throw new ArgumentException(
                    "La capacidad máxima debe ser mayor a cero.",
                    nameof(capacidadMaxima));

            AreaId = areaId;
            PisoId = pisoId;
            Nombre = nombre.Trim();
            CapacidadMaxima = capacidadMaxima;
            Estado = estado;
            CodigoAula = codigoAula?.Trim() ?? string.Empty;
        }

    }
}