using System;

namespace CN.Entidades
{
    public class Bloqueados
    {
        public int BloqueadoId { get; }
        public int PersonaId { get; }
        public DateTime FechaInicio { get; }
        public bool Estado { get; }
        public string Motivo { get; }
        public DateTime FechaFin { get; }

        public Bloqueados(
            int bloqueadoId,
            int personaId,
            DateTime fechaInicio,
            bool estado,
            string motivo,
            DateTime fechaFin)
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe seleccionar una persona válida.", nameof(personaId));

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("El motivo del bloqueo es obligatorio.", nameof(motivo));

            if (fechaFin < fechaInicio)
                throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.", nameof(fechaFin));

            BloqueadoId = bloqueadoId;
            PersonaId = personaId;
            FechaInicio = fechaInicio;
            Estado = estado;
            Motivo = motivo.Trim();
            FechaFin = fechaFin;
        }
    }
}