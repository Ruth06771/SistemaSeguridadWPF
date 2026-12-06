using System;

namespace CN.Entidades
{
    public class CentroAlertas
    {
        public int CentroAlertaId { get; }
        public int AreaId { get; }
        public int RegistroAccesoId { get; }
        public DateTime FechaHora { get; }

        public CentroAlertas(
            int centroAlertaId,
            int areaId,
            int registroAccesoId,
            DateTime fechaHora)
        {
            if (areaId <= 0)
                throw new ArgumentException("Debe especificar un área válida.", nameof(areaId));

            if (registroAccesoId <= 0)
                throw new ArgumentException("Debe especificar un registro de acceso válido.", nameof(registroAccesoId));

            CentroAlertaId = centroAlertaId;
            AreaId = areaId;
            RegistroAccesoId = registroAccesoId;
            FechaHora = fechaHora == default ? DateTime.Now : fechaHora;
        }
    }
}