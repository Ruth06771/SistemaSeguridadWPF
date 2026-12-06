using System;

namespace CN.Entidades
{
    public class PasesEspeciales
    {
        public int PaseEspecialId { get; }
        public int PersonaId { get; }
        public int LectorId { get; }
        public string Motivo { get; }
        public DateTime FechaInicio { get; }
        public DateTime FechaFin { get; }
        public bool Estado { get; }

        public PasesEspeciales(
            int paseEspecialId,
            int personaId,
            int lectorId,
            string motivo,
            DateTime fechaInicio,
            DateTime fechaFin,
            bool estado = true)
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe seleccionar una persona válida.", nameof(personaId));

            if (lectorId <= 0)
                throw new ArgumentException("Debe seleccionar un lector válido.", nameof(lectorId));

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("El motivo del pase especial es obligatorio.", nameof(motivo));

            if (fechaFin < fechaInicio)
                throw new ArgumentException("La fecha de fin no puede ser anterior a la fecha de inicio.", nameof(fechaFin));

            PaseEspecialId = paseEspecialId;
            PersonaId = personaId;
            LectorId = lectorId;
            Motivo = motivo.Trim();
            FechaInicio = fechaInicio;
            FechaFin = fechaFin;
            Estado = estado;
        }
    }
}