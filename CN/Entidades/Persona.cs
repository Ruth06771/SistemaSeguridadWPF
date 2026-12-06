using System;

namespace CN.Entidades
{
    public class Persona
    {
        public int PersonaId { get; }
        public string Nombre { get; }
        public string Apellidos { get; }
        public DateOnly FechaNacimiento { get; }
        public string Correo { get; }
        public string Telefono { get; }
        public string NumeroCarnet { get; }
        public string Sexo { get; }
        public string TipoSangre { get; }
        public bool Estado { get; }
        public DateTime FechaRegistro { get; }
        public string Direccion { get; }
        public string TipoPersona { get; }
        public string TarjetaUid { get; }
        public string TarjetaPin { get; }
        public bool TarjetaEstado { get; }

        public Persona(
            int personaId,
            string nombre,
            string apellidos,
            DateOnly fechaNacimiento,
            string correo,
            string telefono,
            string numeroCarnet,
            string sexo,
            string tipoSangre,
            bool estado,
            DateTime fechaRegistro,
            string direccion,
            string tipoPersona,
            string tarjetaUid = "",
            string tarjetaPin = "",
            bool tarjetaEstado = false)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la persona es obligatorio.", nameof(nombre));

            if (string.IsNullOrWhiteSpace(apellidos))
                throw new ArgumentException("Los apellidos son obligatorios.", nameof(apellidos));

            if (string.IsNullOrWhiteSpace(numeroCarnet))
                throw new ArgumentException("El número de carnet (CI) es obligatorio.", nameof(numeroCarnet));

            if (string.IsNullOrWhiteSpace(correo))
                throw new ArgumentException("El correo electrónico es obligatorio.", nameof(correo));

            PersonaId = personaId;
            Nombre = nombre.Trim();
            Apellidos = apellidos.Trim();
            FechaNacimiento = fechaNacimiento;
            Correo = correo.Trim();
            Telefono = telefono?.Trim() ?? string.Empty;
            NumeroCarnet = numeroCarnet.Trim();
            Sexo = sexo?.Trim() ?? "Femenino";
            TipoSangre = tipoSangre?.Trim() ?? "O+";
            Estado = estado;
            FechaRegistro = fechaRegistro == default ? DateTime.Now : fechaRegistro;
            Direccion = direccion?.Trim() ?? string.Empty;
            TipoPersona = string.IsNullOrWhiteSpace(tipoPersona) ? "Estudiante" : tipoPersona.Trim();
            TarjetaUid = tarjetaUid?.Trim() ?? string.Empty;
            TarjetaPin = tarjetaPin?.Trim() ?? string.Empty;
            TarjetaEstado = tarjetaEstado;
        }

        public string NombreCompleto() => $"{Nombre} {Apellidos}".Trim();
    }
}