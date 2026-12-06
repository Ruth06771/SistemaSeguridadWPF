using CN.Entidades;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class PersonaVisualItem : ViewModelBase
    {
        public Persona Entidad { get; }

        public int PersonaId => Entidad.PersonaId;
        public string Nombre => Entidad.Nombre;
        public string Apellidos => Entidad.Apellidos;
        public string NombreCompleto => Entidad.NombreCompleto();
        public string Correo => Entidad.Correo;
        public string Ci => Entidad.NumeroCarnet;
        public string Telefono => Entidad.Telefono;
        public string Direccion => Entidad.Direccion;
        public string Sexo => Entidad.Sexo;
        public string TipoSangre => Entidad.TipoSangre;
        public DateOnly FechaNacimiento => Entidad.FechaNacimiento;
        public string TipoPersona => Entidad.TipoPersona;
        public DateTime FechaRegistro => Entidad.FechaRegistro;

        // PROPIEDADES PARA LOS CHIPS Y PÍLDORAS DE LA TABLA
        public bool TieneTarjeta => !string.IsNullOrWhiteSpace(Entidad.TarjetaUid);
        public string UidTarjeta => TieneTarjeta ? Entidad.TarjetaUid : "Sin Asignar";
        public bool EsActivo => Entidad.Estado;
        public string Estado => Entidad.Estado ? "Activo" : "Inactivo";
        public string EstadoTexto => Estado;

        public PersonaVisualItem(Persona entidad)
        {
            Entidad = entidad ?? throw new ArgumentNullException(nameof(entidad));
        }

        public string Iniciales
        {
            get
            {
                string n = !string.IsNullOrWhiteSpace(Nombre) ? Nombre.Trim()[0].ToString().ToUpper() : "U";
                string a = !string.IsNullOrWhiteSpace(Apellidos) ? Apellidos.Trim()[0].ToString().ToUpper() : "";
                return $"{n}{a}";
            }
        }

        private static SolidColorBrush ObtenerPincel(string hex)
            => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));

        // COLORES DARK CYBERPUNK PARA EL AVATAR SEGÚN ROL
        public SolidColorBrush AvatarBackground => TipoPersona.ToUpper() switch
        {
            "ESTUDIANTE" => ObtenerPincel("#102A36"),     // Cian oscuro
            "DOCENTE" => ObtenerPincel("#112E1E"),        // Verde oscuro
            "ADMINISTRATIVO" => ObtenerPincel("#1E2638"), // Azul acero oscuro
            _ => ObtenerPincel("#1C232E")
        };

        public SolidColorBrush AvatarForeground => TipoPersona.ToUpper() switch
        {
            "ESTUDIANTE" => ObtenerPincel("#00DCE5"),     // Cian neón
            "DOCENTE" => ObtenerPincel("#34D399"),        // Verde esmeralda
            "ADMINISTRATIVO" => ObtenerPincel("#60A5FA"), // Azul brillante
            _ => ObtenerPincel("#A0AEC0")
        };
    }
}