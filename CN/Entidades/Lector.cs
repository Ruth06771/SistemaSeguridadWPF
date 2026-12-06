using System;

namespace CN.Entidades
{
    public class Lector
    {
        public int LectorId { get; }
        public int AreaId { get; }
        public string Codigo { get; }
        public string Ip { get; }
        public string Mac { get; }
        public string TipoAcceso { get; }
        public bool Estado { get; }
        public DateTime UltimoPing { get; }

        public Lector(
            int lectorId,
            int areaId,
            string codigo,
            string ip,
            string mac,
            string tipoAcceso,
            bool estado = true,
            DateTime ultimoPing = default)
        {
            if (areaId <= 0)
                throw new ArgumentException("Debe asignar el lector a un área válida.", nameof(areaId));

            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código del lector es obligatorio.", nameof(codigo));

            if (string.IsNullOrWhiteSpace(ip))
                throw new ArgumentException("La dirección IP del lector es obligatoria.", nameof(ip));

            if (string.IsNullOrWhiteSpace(tipoAcceso))
                throw new ArgumentException("El tipo de acceso del lector es obligatorio.", nameof(tipoAcceso));

            LectorId = lectorId;
            AreaId = areaId;
            Codigo = codigo.Trim();
            Ip = ip.Trim();
            Mac = mac?.Trim() ?? string.Empty;
            TipoAcceso = tipoAcceso.Trim();
            Estado = estado;
            UltimoPing = ultimoPing == default ? DateTime.Now : ultimoPing;
        }
    }
}