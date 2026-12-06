using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class ParametrosGeneralesViewModel : ViewModelBase
    {
        private readonly IConfiguracionSistemaDao _configDao;
        private readonly IUsuariosDao _usuariosDao;

        private int _configIdActual = 0;
        private int _usuarioIdActual = 1;

        // =========================================================
        // PROPIEDADES ENLAZADAS A LA VISTA
        // =========================================================
        private string _intentosFallidosBloqueo = "3";
        public string IntentosFallidosBloqueo
        {
            get => _intentosFallidosBloqueo;
            set => SetProperty(ref _intentosFallidosBloqueo, value);
        }

        private string _tiempoInactividadMinutos = "15";
        public string TiempoInactividadMinutos
        {
            get => _tiempoInactividadMinutos;
            set => SetProperty(ref _tiempoInactividadMinutos, value);
        }

        private string _toleranciaMarcajeMinutos = "15";
        public string ToleranciaMarcajeMinutos
        {
            get => _toleranciaMarcajeMinutos;
            set => SetProperty(ref _toleranciaMarcajeMinutos, value);
        }

        private string _tiempoAntiPassbackMinutos = "10";
        public string TiempoAntiPassbackMinutos
        {
            get => _tiempoAntiPassbackMinutos;
            set => SetProperty(ref _tiempoAntiPassbackMinutos, value);
        }

        private bool _alertasAutomaticasActivas = true;
        public bool AlertasAutomaticasActivas
        {
            get => _alertasAutomaticasActivas;
            set => SetProperty(ref _alertasAutomaticasActivas, value);
        }

        private string _ultimaActualizacionTexto = "Sin sincronizar";
        public string UltimaActualizacionTexto
        {
            get => _ultimaActualizacionTexto;
            set => SetProperty(ref _ultimaActualizacionTexto, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarParametrosCommand { get; }
        public ICommand RestablecerValoresCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public ParametrosGeneralesViewModel(
            IConfiguracionSistemaDao configDao,
            IUsuariosDao usuariosDao)
        {
            _configDao = configDao ?? throw new ArgumentNullException(nameof(configDao));
            _usuariosDao = usuariosDao ?? throw new ArgumentNullException(nameof(usuariosDao));

            GuardarParametrosCommand = new AsyncRelayCommand(_ => GuardarParametrosAsync());
            RestablecerValoresCommand = new RelayCommand(_ => RestablecerValoresPorDefecto());

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGA DESDE API (TblConfiguracionSistema)
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var usuarios = await _usuariosDao.ObtenerTodos();
                var usuarioActivo = usuarios.FirstOrDefault(u => u.Estado) ?? usuarios.FirstOrDefault();
                if (usuarioActivo != null)
                    _usuarioIdActual = usuarioActivo.UsuarioId;

                var listaConfigs = await _configDao.ObtenerTodos();
                var config = listaConfigs
                    .OrderByDescending(c => c.FechaActualizacion)
                    .ThenByDescending(c => c.ConfigId)
                    .FirstOrDefault();

                if (config != null)
                {
                    _configIdActual = config.ConfigId;
                    if (config.UsuarioId > 0)
                        _usuarioIdActual = config.UsuarioId;

                    IntentosFallidosBloqueo = config.IntentosFallidosBloqueo.ToString();
                    TiempoInactividadMinutos = config.InactividadSesion.ToString();
                    ToleranciaMarcajeMinutos = config.ToleranciaMarcajeMinutos.ToString();
                    TiempoAntiPassbackMinutos = config.TiempoAntipassback.ToString();
                    AlertasAutomaticasActivas = config.AlertasIntentosDenegados == 1;
                    UltimaActualizacionTexto = $"Actualizado: {config.FechaActualizacion:dd/MM/yyyy HH:mm}";
                }
                else
                {
                    _configIdActual = 0;
                    AplicarValoresPorDefectoEnMemoria();
                    UltimaActualizacionTexto = "Valores por defecto (pendiente guardar)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los parámetros del sistema: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // GUARDAR / ACTUALIZAR PARÁMETROS
        // =========================================================
        private async Task GuardarParametrosAsync()
        {
            try
            {
                if (!int.TryParse(IntentosFallidosBloqueo, out int intentos) || intentos <= 0)
                {
                    MessageBox.Show("Ingrese un número válido mayor a 0 para 'Intentos fallidos antes de bloqueo'.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(TiempoInactividadMinutos, out int inactividad) || inactividad <= 0)
                {
                    MessageBox.Show("Ingrese un número válido mayor a 0 para 'Tiempo de inactividad de sesión'.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(ToleranciaMarcajeMinutos, out int tolerancia) || tolerancia < 0)
                {
                    MessageBox.Show("Ingrese un número válido para 'Tolerancia de marcaje académico'.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!int.TryParse(TiempoAntiPassbackMinutos, out int antipassback) || antipassback < 0)
                {
                    MessageBox.Show("Ingrese un número válido para 'Tiempo Anti-Passback'.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var ahora = DateTime.Now;
                var entidad = new ConfiguracionSistema(
                    _configIdActual,
                    _usuarioIdActual,
                    intentos,
                    inactividad,
                    tolerancia,
                    antipassback,
                    AlertasAutomaticasActivas ? 1 : 0,
                    ahora
                );

                if (_configIdActual == 0)
                {
                    await _configDao.Crear(entidad);
                    MessageBox.Show("Parámetros generales registrados correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _configDao.Actualizar(entidad);
                    MessageBox.Show("Parámetros generales actualizados correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                await CargarDatosAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Dominio", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar parámetros generales: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // RESTABLECER VALORES POR DEFECTO
        // =========================================================
        private void RestablecerValoresPorDefecto()
        {
            var confirm = MessageBox.Show(
                "¿Desea restablecer los campos a los valores recomendados por defecto (3 intentos, 15 min sesión, 15 min tolerancia, 10 min anti-passback, alertas activas)?\n\nLuego presione 'GUARDAR PARÁMETROS GENERALES' para aplicarlos.",
                "Restablecer Valores",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm == MessageBoxResult.Yes)
            {
                AplicarValoresPorDefectoEnMemoria();
            }
        }

        private void AplicarValoresPorDefectoEnMemoria()
        {
            IntentosFallidosBloqueo = "3";
            TiempoInactividadMinutos = "15";
            ToleranciaMarcajeMinutos = "15";
            TiempoAntiPassbackMinutos = "10";
            AlertasAutomaticasActivas = true;
        }
    }
}