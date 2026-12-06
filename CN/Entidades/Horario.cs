using System;

namespace CN.Entidades
{
    public class Horario
    {
        public int HorarioId { get; }
        public int AreaId { get; }
        public DateTime FechaInicio { get; }
        public DateTime FechaFin { get; }

        public Horario(int horarioId, int areaId, DateTime fechaInicio, DateTime fechaFin)
        {
            if (areaId <= 0)
                throw new ArgumentException("Debe seleccionar un área válida.", nameof(areaId));

            if (fechaFin < fechaInicio)
                throw new ArgumentException("La fecha de fin del horario no puede ser anterior a la fecha de inicio.", nameof(fechaFin));

            HorarioId = horarioId;
            AreaId = areaId;
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
        }
    }
}