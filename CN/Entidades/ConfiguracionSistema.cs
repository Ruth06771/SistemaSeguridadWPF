using System;

namespace CN.Entidades
{
    public class ConfiguracionSistema
    {
        public int ConfigId { get; }
        public int UsuarioId { get; }
        public int IntentosFallidosBloqueo { get; }
        public int InactividadSesion { get; }
        public int ToleranciaMarcajeMinutos { get; }
        public int TiempoAntipassback { get; }
        public int AlertasIntentosDenegados { get; }
        public DateTime FechaActualizacion { get; }

        public ConfiguracionSistema(
            int configId,
            int usuarioId,
            int intentosFallidosBloqueo,
            int inactividadSesion,
            int toleranciaMarcajeMinutos,
            int tiempoAntipassback,
            int alertasIntentosDenegados,
            DateTime fechaActualizacion)
        {
            if (usuarioId <= 0)
                throw new ArgumentException("Debe especificar el usuario que modifica la configuración.", nameof(usuarioId));

            if (intentosFallidosBloqueo <= 0)
                throw new ArgumentException("Los intentos fallidos de bloqueo deben ser mayores a cero.", nameof(intentosFallidosBloqueo));

            if (inactividadSesion <= 0)
                throw new ArgumentException("El tiempo de inactividad de sesión debe ser mayor a cero.", nameof(inactividadSesion));

            if (toleranciaMarcajeMinutos < 0)
                throw new ArgumentException("La tolerancia de marcaje no puede ser negativa.", nameof(toleranciaMarcajeMinutos));

            if (tiempoAntipassback < 0)
                throw new ArgumentException("El tiempo antipassback no puede ser negativo.", nameof(tiempoAntipassback));

            if (alertasIntentosDenegados <= 0)
                throw new ArgumentException("El umbral de alertas por intentos denegados debe ser mayor a cero.", nameof(alertasIntentosDenegados));

            ConfigId = configId;
            UsuarioId = usuarioId;
            IntentosFallidosBloqueo = intentosFallidosBloqueo;
            InactividadSesion = inactividadSesion;
            ToleranciaMarcajeMinutos = toleranciaMarcajeMinutos;
            TiempoAntipassback = tiempoAntipassback;
            AlertasIntentosDenegados = alertasIntentosDenegados;
            FechaActualizacion = fechaActualizacion == default ? DateTime.Now : fechaActualizacion;
        }
    }
}