using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class ConfiguracionSistemaViewModel : ViewModelBase
    {
        private readonly IConfiguracionSistemaDao _configDao;
        private readonly IUsuariosDao _usuarioDao;
        private readonly IPersonasDao? _personaDao;

        private List<UsuarioConfigOpcion> _todosLosUsuarios = new();
        private List<ConfiguracionSistema> _configuracionesCache = new();
        private int _configIdActual = 0;
        private bool _actualizandoTextoDesdeSeleccion = false;

        public ObservableCollection<UsuarioConfigOpcion> UsuariosFiltrados { get; } = new();

        // =========================================================
        // BUSCADOR DESPLEGABLE UNIFICADO DE USUARIO
        // =========================================================
        private string _textoBusquedaUsuario = string.Empty;
        public string TextoBusquedaUsuario
        {
            get => _textoBusquedaUsuario;
            set
            {
                if (SetProperty(ref _textoBusquedaUsuario, value) && !_actualizandoTextoDesdeSeleccion)
                {
                    FiltrarUsuarios();
                    EsListaAbierta = true;
                }
            }
        }

        private bool _esListaAbierta;
        public bool EsListaAbierta
        {
            get => _esListaAbierta;
            set => SetProperty(ref _esListaAbierta, value);
        }

        private UsuarioConfigOpcion? _usuarioSeleccionado;
        public UsuarioConfigOpcion? UsuarioSeleccionado
        {
            get => _usuarioSeleccionado;
            set
            {
                if (SetProperty(ref _usuarioSeleccionado, value))
                {
                    if (value != null)
                    {
                        _actualizandoTextoDesdeSeleccion = true;
                        TextoBusquedaUsuario = value.TextoDisplay;
                        _actualizandoTextoDesdeSeleccion = false;
                        EsListaAbierta = false;
                    }
                    CargarConfiguracionDeUsuarioSeleccionado();
                }
            }
        }

        // =========================================================
        // PARÁMETROS DE TblConfiguracionSistema
        // =========================================================
        private int _intentosFallidosBloqueo = 3;
        public int IntentosFallidosBloqueo
        {
            get => _intentosFallidosBloqueo;
            set => SetProperty(ref _intentosFallidosBloqueo, value);
        }

        private int _inactividadSesion = 15;
        public int InactividadSesion
        {
            get => _inactividadSesion;
            set => SetProperty(ref _inactividadSesion, value);
        }

        private int _toleranciaMarcajeMinutos = 10;
        public int ToleranciaMarcajeMinutos
        {
            get => _toleranciaMarcajeMinutos;
            set => SetProperty(ref _toleranciaMarcajeMinutos, value);
        }

        private int _tiempoAntipassback = 30;
        public int TiempoAntipassback
        {
            get => _tiempoAntipassback;
            set => SetProperty(ref _tiempoAntipassback, value);
        }

        private int _alertasIntentosDenegados = 3;
        public int AlertasIntentosDenegados
        {
            get => _alertasIntentosDenegados;
            set => SetProperty(ref _alertasIntentosDenegados, value);
        }

        // =========================================================
        // ESTADO DE BOTONES Y METADATOS
        // =========================================================
        public bool TieneConfiguracionExistente => _configIdActual > 0;
        public bool EsConfiguracionNueva => _configIdActual == 0 && UsuarioSeleccionado != null;

        private string _estadoRegistroTexto = "Sin registro previo (se creará al guardar)";
        public string EstadoRegistroTexto
        {
            get => _estadoRegistroTexto;
            set => SetProperty(ref _estadoRegistroTexto, value);
        }

        private string _ultimaActualizacionTexto = "Pendiente de guardar";
        public string UltimaActualizacionTexto
        {
            get => _ultimaActualizacionTexto;
            set => SetProperty(ref _ultimaActualizacionTexto, value);
        }

        private string _mensajeEstado = "Sincronizando usuarios y configuraciones...";
        public string MensajeEstado
        {
            get => _mensajeEstado;
            set => SetProperty(ref _mensajeEstado, value);
        }

        public ICommand GuardarConfiguracionCommand { get; }
        public ICommand ActualizarConfiguracionCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand LimpiarBusquedaCommand { get; }
        public ICommand AlternarListaCommand { get; }

        public ConfiguracionSistemaViewModel(
            IConfiguracionSistemaDao configDao,
            IUsuariosDao usuarioDao,
            IPersonasDao? personaDao = null)
        {
            _configDao = configDao ?? throw new ArgumentNullException(nameof(configDao));
            _usuarioDao = usuarioDao ?? throw new ArgumentNullException(nameof(usuarioDao));
            _personaDao = personaDao;

            GuardarConfiguracionCommand = new AsyncRelayCommand(_ => GuardarNuevaAsync());
            ActualizarConfiguracionCommand = new AsyncRelayCommand(_ => ActualizarExistenteAsync());
            CancelarCommand = new RelayCommand(_ => CancelarEdicion());
            LimpiarBusquedaCommand = new RelayCommand(_ =>
            {
                _actualizandoTextoDesdeSeleccion = true;
                TextoBusquedaUsuario = string.Empty;
                _actualizandoTextoDesdeSeleccion = false;
                FiltrarUsuarios();
                EsListaAbierta = true;
            });
            AlternarListaCommand = new RelayCommand(_ =>
            {
                if (!EsListaAbierta)
                    MostrarTodosEnLista();
                EsListaAbierta = !EsListaAbierta;
            });

            _ = CargarDatosAsync();
        }

        public async Task CargarDatosAsync()
        {
            try
            {
                MensajeEstado = "Cargando usuarios desde PostgreSQL...";

                var usuariosTask = _usuarioDao.ObtenerTodos();
                var configsTask = _configDao.ObtenerTodos();
                var personasTask = _personaDao != null ? _personaDao.ObtenerTodos() : Task.FromResult(new List<Persona>());

                await Task.WhenAll(usuariosTask, configsTask, personasTask);

                var usuarios = usuariosTask.Result ?? new List<Usuarios>();
                _configuracionesCache = configsTask.Result ?? new List<ConfiguracionSistema>();
                var personas = personasTask.Result ?? new List<Persona>();

                int usuarioPrevioId = UsuarioSeleccionado?.UsuarioId ?? 0;
                _todosLosUsuarios.Clear();

                foreach (var u in usuarios)
                {
                    var persona = personas.FirstOrDefault(p => p.PersonaId == u.PersonaId);

                    string nombreCompleto = persona != null
                        ? persona.NombreCompleto()
                        : $"Usuario #{u.UsuarioId}";

                    string rolNombre = $"Perfil #{u.PerfilId}";
                    string estadoTexto = u.Estado ? "Activo" : "Inactivo";

                    _todosLosUsuarios.Add(new UsuarioConfigOpcion(
                        u.UsuarioId,
                        nombreCompleto,
                        u.Correo,
                        rolNombre,
                        estadoTexto,
                        $"{nombreCompleto} ({u.Correo})"));
                }

                MostrarTodosEnLista();

                if (UsuariosFiltrados.Count > 0)
                {
                    UsuarioSeleccionado = UsuariosFiltrados.FirstOrDefault(x => x.UsuarioId == usuarioPrevioId)
                                          ?? UsuariosFiltrados[0];
                }
                else
                {
                    MensajeEstado = "No se encontraron usuarios registrados en dbo.TblUsuarios.";
                }
            }
            catch (Exception ex)
            {
                MensajeEstado = $"Error al cargar configuración: {ex.Message}";
            }
        }

        private void MostrarTodosEnLista()
        {
            UsuariosFiltrados.Clear();
            foreach (var item in _todosLosUsuarios)
                UsuariosFiltrados.Add(item);
        }

        private void FiltrarUsuarios()
        {
            string filtro = TextoBusquedaUsuario?.Trim() ?? string.Empty;

            if (UsuarioSeleccionado != null &&
                filtro.Equals(UsuarioSeleccionado.TextoDisplay, StringComparison.OrdinalIgnoreCase))
            {
                MostrarTodosEnLista();
                return;
            }

            var coincidencias = string.IsNullOrEmpty(filtro)
                ? _todosLosUsuarios
                : _todosLosUsuarios.Where(u =>
                    u.NombreCompleto.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    u.Correo.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    u.RolNombre.Contains(filtro, StringComparison.OrdinalIgnoreCase)).ToList();

            UsuariosFiltrados.Clear();
            foreach (var item in coincidencias)
                UsuariosFiltrados.Add(item);
        }

        private void CargarConfiguracionDeUsuarioSeleccionado()
        {
            if (UsuarioSeleccionado == null)
            {
                _configIdActual = 0;
                NotificarCambioEstadoBotones();
                return;
            }

            var config = _configuracionesCache
                .Where(c => c.UsuarioId == UsuarioSeleccionado.UsuarioId)
                .OrderByDescending(c => c.ConfigId)
                .FirstOrDefault();

            if (config != null)
            {
                _configIdActual = config.ConfigId;
                IntentosFallidosBloqueo = config.IntentosFallidosBloqueo;
                InactividadSesion = config.InactividadSesion;
                ToleranciaMarcajeMinutos = config.ToleranciaMarcajeMinutos;
                TiempoAntipassback = config.TiempoAntipassback;
                AlertasIntentosDenegados = config.AlertasIntentosDenegados;

               
                UltimaActualizacionTexto = config.FechaActualizacion.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
                MensajeEstado = $"Parámetros cargados para {UsuarioSeleccionado.NombreCompleto}.";
            }
            else
            {
                _configIdActual = 0;
                AplicarValoresPorDefecto();
                EstadoRegistroTexto = "Sin configuración guardada (valores sugeridos)";
                UltimaActualizacionTexto = "Aún no guardado";
                MensajeEstado = $"{UsuarioSeleccionado.NombreCompleto} no tiene configuración previa. Pulse Guardar Configuración para crearla.";
            }

            NotificarCambioEstadoBotones();
        }

        private void NotificarCambioEstadoBotones()
        {
            OnPropertyChanged(nameof(TieneConfiguracionExistente));
            OnPropertyChanged(nameof(EsConfiguracionNueva));
        }

        private void AplicarValoresPorDefecto()
        {
            IntentosFallidosBloqueo = 3;
            InactividadSesion = 15;
            ToleranciaMarcajeMinutos = 10;
            TiempoAntipassback = 30;
            AlertasIntentosDenegados = 3;
        }

        private void CancelarEdicion()
        {
            CargarConfiguracionDeUsuarioSeleccionado();
            if (UsuarioSeleccionado != null)
                MensajeEstado = $"Cambios descartados para {UsuarioSeleccionado.NombreCompleto}.";
        }

        private async Task GuardarNuevaAsync()
        {
            if (UsuarioSeleccionado == null)
            {
                MessageBox.Show("Seleccione un usuario antes de guardar la configuración.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                MensajeEstado = "Creando configuración";

                var entidad = new ConfiguracionSistema(
                    0,
                    UsuarioSeleccionado.UsuarioId,
                    IntentosFallidosBloqueo,
                    InactividadSesion,
                    ToleranciaMarcajeMinutos,
                    TiempoAntipassback,
                    AlertasIntentosDenegados,
                    DateTime.UtcNow);

                await _configDao.Crear(entidad);
                await CargarDatosAsync();

                MessageBox.Show($"Configuración guardada correctamente para {UsuarioSeleccionado.NombreCompleto}.",
                    "Configuración del Sistema", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Valor inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en la API:\n{ex.Message}", "Error API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task ActualizarExistenteAsync()
        {
            if (UsuarioSeleccionado == null || _configIdActual <= 0)
            {
                MessageBox.Show("Este usuario aún no tiene una configuración guardada. Use 'Guardar Configuración'.", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                MensajeEstado = $"Actualizando configuración #{_configIdActual} ";

                var entidad = new ConfiguracionSistema(
                    _configIdActual,
                    UsuarioSeleccionado.UsuarioId,
                    IntentosFallidosBloqueo,
                    InactividadSesion,
                    ToleranciaMarcajeMinutos,
                    TiempoAntipassback,
                    AlertasIntentosDenegados,
                    DateTime.UtcNow);

                await _configDao.Actualizar(entidad);
                await CargarDatosAsync();

                MessageBox.Show($"Configuración actualizada correctamente para {UsuarioSeleccionado.NombreCompleto}.",
                    "Configuración del Sistema", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Valor inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar en la API:\n{ex.Message}", "Error API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    public sealed record UsuarioConfigOpcion(
        int UsuarioId,
        string NombreCompleto,
        string Correo,
        string RolNombre,
        string EstadoTexto,
        string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }
}