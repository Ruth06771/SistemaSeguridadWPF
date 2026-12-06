using System;

namespace CN.Entidades
{
    public class RegistroAcceso
    {
        public int RegistroAccesoId { get; }
        public int PersonaId { get; }
        public int LectorId { get; }
        public bool Autorizado { get; }
        public string MotivoDenegacion { get; }
        public DateTime FechaHora { get; }

        public RegistroAcceso(
            int registroAccesoId,
            int personaId,
            int lectorId,
            bool autorizado,
            string motivoDenegacion = "",
            DateTime fechaHora = default)
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe especificar una persona válida.", nameof(personaId));

            if (lectorId <= 0)
                throw new ArgumentException("Debe especificar un lector válido.", nameof(lectorId));

            if (!autorizado && string.IsNullOrWhiteSpace(motivoDenegacion))
                throw new ArgumentException("Debe indicar el motivo cuando el acceso es denegado.", nameof(motivoDenegacion));

            RegistroAccesoId = registroAccesoId;
            PersonaId = personaId;
            LectorId = lectorId;
            Autorizado = autorizado;
            MotivoDenegacion = motivoDenegacion?.Trim() ?? string.Empty;
            FechaHora = fechaHora == default ? DateTime.Now : fechaHora;
        }
    }
}