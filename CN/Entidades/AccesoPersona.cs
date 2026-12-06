using System;

namespace CN.Entidades
{
    public class AccesoPersona
    {
        public int AccesoId { get; }
        public int RegistroId { get; }
        public int PersonaId { get; }

        public AccesoPersona(int accesoId, int registroId, int personaId)
        {
            if (registroId <= 0)
                throw new ArgumentException("Debe especificar un registro de acceso válido.", nameof(registroId));

            if (personaId <= 0)
                throw new ArgumentException("Debe especificar una persona válida.", nameof(personaId));

            AccesoId = accesoId;
            RegistroId = registroId;
            PersonaId = personaId;
        }
    }
}