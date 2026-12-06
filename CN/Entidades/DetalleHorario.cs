using System;

namespace CN.Entidades
{
    public class DetalleHorario
    {
        public int DetalleHorarioId { get; }
        public int HorarioId { get; }
        public int GrupoId { get; }
        public string Dia { get; }
        public TimeOnly HoraInicio { get; }
        public TimeOnly HoraFin { get; }

        public DetalleHorario(
            int detalleHorarioId,
            int horarioId,
            int grupoId,
            string dia,
            TimeOnly horaInicio,
            TimeOnly horaFin)
        {
            if (horarioId <= 0)
                throw new ArgumentException("Debe seleccionar un horario válido.", nameof(horarioId));

            if (grupoId <= 0)
                throw new ArgumentException("Debe seleccionar un grupo válido.", nameof(grupoId));

            if (string.IsNullOrWhiteSpace(dia))
                throw new ArgumentException("El día de la semana es obligatorio.", nameof(dia));

            if (horaFin <= horaInicio)
                throw new ArgumentException("La hora de fin debe ser posterior a la hora de inicio.", nameof(horaFin));

            DetalleHorarioId = detalleHorarioId;
            HorarioId = horarioId;
            GrupoId = grupoId;
            Dia = dia.Trim();
            HoraInicio = horaInicio;
            HoraFin = horaFin;
        }
    }
}