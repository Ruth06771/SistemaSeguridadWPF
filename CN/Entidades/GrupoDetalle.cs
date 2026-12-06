using System;

namespace CN.Entidades
{
    public class GrupoDetalle
    {
        public int GrupoDetalleId { get; }
        public int PersonaId { get; }
        public int GrupoId { get; }
        public DateTime Fecha { get; }
        public string Tipo { get; }
        public string Estado { get; }

        public GrupoDetalle(
            int grupoDetalleId,
            int personaId,
            int grupoId,
            DateTime fecha,
            string tipo,
            string estado = "ACTIVO")
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe seleccionar una persona válida.", nameof(personaId));

            if (grupoId <= 0)
                throw new ArgumentException("Debe seleccionar un grupo válido.", nameof(grupoId));

            if (string.IsNullOrWhiteSpace(tipo))
                throw new ArgumentException("El tipo de asignación es obligatorio.", nameof(tipo));

            GrupoDetalleId = grupoDetalleId;
            PersonaId = personaId;
            GrupoId = grupoId;
            Fecha = fecha == default ? DateTime.Now : fecha;
            Tipo = tipo.Trim();
            Estado = string.IsNullOrWhiteSpace(estado) ? "ACTIVO" : estado.Trim();
        }
    }
}