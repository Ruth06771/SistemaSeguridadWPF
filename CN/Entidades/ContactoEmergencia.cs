using System;

namespace CN.Entidades
{
    public class ContactoEmergencia
    {
        public int ContactoEmergenciaId { get; }
        public int PersonaId { get; }
        public string Nombre { get; }
        public string Telefono { get; }
        public string Relacion { get; }
        public string Direccion { get; }

        public ContactoEmergencia(
            int contactoEmergenciaId,
            int personaId,
            string nombre,
            string telefono,
            string relacion,
            string direccion = "")
        {
            if (personaId <= 0)
                throw new ArgumentException("Debe asociar el contacto a una persona válida.", nameof(personaId));

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del contacto de emergencia es obligatorio.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(telefono))
                throw new ArgumentException("El teléfono del contacto de emergencia es obligatorio.", nameof(telefono));

            if (string.IsNullOrWhiteSpace(relacion))
                throw new ArgumentException("La relación/parentesco del contacto es obligatoria.", nameof(relacion));

            ContactoEmergenciaId = contactoEmergenciaId;
            PersonaId = personaId;
            Nombre = nombre.Trim();
            Telefono = telefono.Trim();
            Relacion = relacion.Trim();
            Direccion = direccion?.Trim() ?? string.Empty;
        }
    }
}