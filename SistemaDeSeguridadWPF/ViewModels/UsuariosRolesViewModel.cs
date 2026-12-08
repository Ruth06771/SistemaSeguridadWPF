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
    public class UsuariosRolesViewModel : ViewModelBase
    {
        private readonly IUsuariosDao _usuariosDao;
        private readonly IPersonasDao _personasDao;
        private readonly IPerfilesDao _perfilesDao;

        private List<Persona> _todasLasPersonas = new();
        private List<Perfil> _todosLosPerfiles = new();
        private List<UsuarioVisualItem> _todosLosUsuariosVisuales = new();
        private List<UsuarioVisualItem> _usuariosFiltrados = new();

        private int _usuarioIdEdicion = 0;
        private string _passwordActualEdicion = string.Empty;
        private bool _actualizandoTextoBusqueda = false;

        // =========================================================
        // FORMULARIO: BUSCADOR FILTRADO DE PERSONA REGISTRADA
        // =========================================================
        private string _busquedaPersonaRegistro = string.Empty;
        public string BusquedaPersonaRegistro
        {
            get => _busquedaPersonaRegistro;
            set
            {
                if (SetProperty(ref _busquedaPersonaRegistro, value))
                {
                    if (!_actualizandoTextoBusqueda)
                    {
                        if (_personaSeleccionadaRegistro != null &&
                            !string.Equals(value, _personaSeleccionadaRegistro.DisplayTexto, StringComparison.Ordinal))
                        {
                            _personaSeleccionadaRegistro = null;
                            OnPropertyChanged(nameof(PersonaSeleccionadaRegistro));
                            OnPropertyChanged(nameof(PersonaSeleccionadaInfo));
                            OnPropertyChanged(nameof(TienePersonaSeleccionada));
                        }

                        FiltrarPersonasLista(abrirDropdown: true);
                    }
                }
            }
        }

        private bool _mostrarResultadosPersona = false;
        public bool MostrarResultadosPersona
        {
            get => _mostrarResultadosPersona;
            set => SetProperty(ref _mostrarResultadosPersona, value);
        }

        private PersonaComboItem? _personaSeleccionadaRegistro;
        public PersonaComboItem? PersonaSeleccionadaRegistro
        {
            get => _personaSeleccionadaRegistro;
            set
            {
                if (SetProperty(ref _personaSeleccionadaRegistro, value))
                {
                    OnPropertyChanged(nameof(PersonaSeleccionadaInfo));
                    OnPropertyChanged(nameof(TienePersonaSeleccionada));

                    if (value != null)
                    {
                        _actualizandoTextoBusqueda = true;
                        BusquedaPersonaRegistro = value.DisplayTexto;
                        _actualizandoTextoBusqueda = false;

                        MostrarResultadosPersona = false;

                        if (_usuarioIdEdicion == 0 &&
                            string.IsNullOrWhiteSpace(CorreoInstitucional) &&
                            !string.IsNullOrWhiteSpace(value.Correo))
                        {
                            CorreoInstitucional = value.Correo;
                        }
                    }
                }
            }
        }

        public bool TienePersonaSeleccionada => PersonaSeleccionadaRegistro != null;

        public string PersonaSeleccionadaInfo =>
            PersonaSeleccionadaRegistro != null
                ? $"✓ Seleccionada: {PersonaSeleccionadaRegistro.NombreCompleto} (ID: {PersonaSeleccionadaRegistro.PersonaId} | CI: {PersonaSeleccionadaRegistro.NumeroCarnet})"
                : "Escriba nombre, apellido o carnet para filtrar";

        public ObservableCollection<PersonaComboItem> PersonasDisponiblesRegistro { get; } = new();

        // =========================================================
        // FORMULARIO: CREDENCIALES, ROL Y ESTADO
        // =========================================================
        private string _correoInstitucional = string.Empty;
        public string CorreoInstitucional
        {
            get => _correoInstitucional;
            set => SetProperty(ref _correoInstitucional, value);
        }

        private int? _perfilSeleccionadoRegistroId;
        public int? PerfilSeleccionadoRegistroId
        {
            get => _perfilSeleccionadoRegistroId;
            set => SetProperty(ref _perfilSeleccionadoRegistroId, value);
        }

        public ObservableCollection<PerfilComboItem> RolesDisponiblesRegistro { get; } = new();

        private string _passwordUsuario = string.Empty;
        public string PasswordUsuario
        {
            get => _passwordUsuario;
            set
            {
                if (SetProperty(ref _passwordUsuario, value))
                {
                    OnPropertyChanged(nameof(PasswordEnmascarada));
                }
            }
        }

        private bool _mostrarPasswordPlano = false;
        public bool MostrarPasswordPlano
        {
            get => _mostrarPasswordPlano;
            set
            {
                if (SetProperty(ref _mostrarPasswordPlano, value))
                {
                    OnPropertyChanged(nameof(PasswordEnmascarada));
                }
            }
        }

        public string PasswordEnmascarada =>
            MostrarPasswordPlano || string.IsNullOrEmpty(PasswordUsuario)
                ? PasswordUsuario
                : new string('•', PasswordUsuario.Length);

        private bool _nuevoUsuarioActivo = true;
        public bool NuevoUsuarioActivo
        {
            get => _nuevoUsuarioActivo;
            set => SetProperty(ref _nuevoUsuarioActivo, value);
        }

        public string TituloFormularioUsuario =>
            _usuarioIdEdicion == 0
                ? "Registrar Nuevo Usuario del Sistema"
                : $"Editando Usuario #USR-{_usuarioIdEdicion:D2}";

        public string TextoBotonGuardarUsuario =>
            _usuarioIdEdicion == 0
                ? "Guardar Usuario"
                : "Actualizar Usuario";

        // =========================================================
        // FILTROS DE TABLA Y PAGINACIÓN
        // =========================================================
        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                {
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        public ObservableCollection<string> ListaRolesFiltro { get; } = new() { "Todos los Roles" };

        private string _rolFiltroSeleccionado = "Todos los Roles";
        public string RolFiltroSeleccionado
        {
            get => _rolFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _rolFiltroSeleccionado, value))
                {
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        public ObservableCollection<string> ListaEstadosFiltro { get; } = new()
        {
            "Todos los Estados",
            "Activos",
            "Inactivos"
        };

        private string _estadoFiltroSeleccionado = "Todos los Estados";
        public string EstadoFiltroSeleccionado
        {
            get => _estadoFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _estadoFiltroSeleccionado, value))
                {
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        public ObservableCollection<UsuarioVisualItem> UsuariosPaginados { get; } = new();

        private UsuarioVisualItem? _usuarioSeleccionado;
        public UsuarioVisualItem? UsuarioSeleccionado
        {
            get => _usuarioSeleccionado;
            set => SetProperty(ref _usuarioSeleccionado, value);
        }

        private int _paginaActual = 1;
        private const int TamanoPagina = 8;

        public int TotalUsuarios => _usuariosFiltrados.Count;

        public string RangoMostrado
        {
            get
            {
                if (_usuariosFiltrados.Count == 0) return "0-0";
                int inicio = ((_paginaActual - 1) * TamanoPagina) + 1;
                int fin = Math.Min(_paginaActual * TamanoPagina, _usuariosFiltrados.Count);
                return $"{inicio}-{fin}";
            }
        }

        public string PaginaActualTexto => $"Página {_paginaActual} de {Math.Max(1, (int)Math.Ceiling((double)_usuariosFiltrados.Count / TamanoPagina))}";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand SeleccionarPersonaCommand { get; }
        public ICommand LimpiarPersonaSeleccionadaCommand { get; }
        public ICommand GuardarUsuarioCommand { get; }
        public ICommand CancelarRegistroCommand { get; }
        public ICommand AlternarVisibilidadPasswordCommand { get; }
        public ICommand CambiarEstadoUsuarioCommand { get; }
        public ICommand EditarUsuarioCommand { get; }
        public ICommand ResetearPasswordCommand { get; }
        public ICommand EliminarUsuarioCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public UsuariosRolesViewModel(
            IUsuariosDao usuariosDao,
            IPersonasDao personasDao,
            IPerfilesDao perfilesDao)
        {
            _usuariosDao = usuariosDao ?? throw new ArgumentNullException(nameof(usuariosDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _perfilesDao = perfilesDao ?? throw new ArgumentNullException(nameof(perfilesDao));

            SeleccionarPersonaCommand = new RelayCommand(p =>
            {
                if (p is PersonaComboItem item)
                    PersonaSeleccionadaRegistro = item;
            });

            LimpiarPersonaSeleccionadaCommand = new RelayCommand(_ =>
            {
                PersonaSeleccionadaRegistro = null;
                _actualizandoTextoBusqueda = true;
                BusquedaPersonaRegistro = string.Empty;
                _actualizandoTextoBusqueda = false;
                FiltrarPersonasLista(abrirDropdown: true);
            });

            GuardarUsuarioCommand = new AsyncRelayCommand(_ => GuardarUsuarioAsync());
            CancelarRegistroCommand = new RelayCommand(_ => LimpiarFormulario());
            AlternarVisibilidadPasswordCommand = new RelayCommand(_ => MostrarPasswordPlano = !MostrarPasswordPlano);
            CambiarEstadoUsuarioCommand = new AsyncRelayCommand(p => CambiarEstadoUsuarioAsync(p as UsuarioVisualItem));
            EditarUsuarioCommand = new RelayCommand(p => CargarUsuarioParaEdicion(p as UsuarioVisualItem));
            ResetearPasswordCommand = new AsyncRelayCommand(p => ResetearPasswordAsync(p as UsuarioVisualItem));
            EliminarUsuarioCommand = new AsyncRelayCommand(p => EliminarUsuarioAsync(p as UsuarioVisualItem));

            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaActual > 1)
                {
                    _paginaActual--;
                    AplicarFiltrosYPaginacion();
                }
            });

            PaginaSiguienteCommand = new RelayCommand(_ =>
            {
                int totalPaginas = Math.Max(1, (int)Math.Ceiling((double)_usuariosFiltrados.Count / TamanoPagina));
                if (_paginaActual < totalPaginas)
                {
                    _paginaActual++;
                    AplicarFiltrosYPaginacion();
                }
            });

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                _todasLasPersonas = await _personasDao.ObtenerTodos();
                _todosLosPerfiles = await _perfilesDao.ObtenerTodos();
                var usuariosApi = await _usuariosDao.ObtenerTodos();

                int? rolPrevio = PerfilSeleccionadoRegistroId;
                RolesDisponiblesRegistro.Clear();
                ListaRolesFiltro.Clear();
                ListaRolesFiltro.Add("Todos los Roles");

                foreach (var perfil in _todosLosPerfiles.OrderBy(p => p.PerfilId))
                {
                    RolesDisponiblesRegistro.Add(new PerfilComboItem(perfil));
                    ListaRolesFiltro.Add(perfil.Nombre);
                }

                if (rolPrevio.HasValue && RolesDisponiblesRegistro.Any(r => r.PerfilId == rolPrevio.Value))
                    PerfilSeleccionadoRegistroId = rolPrevio.Value;
                else if (RolesDisponiblesRegistro.Count > 0)
                    PerfilSeleccionadoRegistroId = RolesDisponiblesRegistro.First().PerfilId;

                if (!ListaRolesFiltro.Contains(RolFiltroSeleccionado))
                    RolFiltroSeleccionado = "Todos los Roles";

                FiltrarPersonasLista(abrirDropdown: false);

                _todosLosUsuariosVisuales.Clear();
                foreach (var u in usuariosApi.OrderBy(x => x.UsuarioId))
                {
                    var persona = _todasLasPersonas.FirstOrDefault(p => p.PersonaId == u.PersonaId);
                    var perfil = _todosLosPerfiles.FirstOrDefault(r => r.PerfilId == u.PerfilId);

                    _todosLosUsuariosVisuales.Add(new UsuarioVisualItem(u, persona, perfil));
                }

                AplicarFiltrosYPaginacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios, personas y roles: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void FiltrarPersonasLista(bool abrirDropdown)
        {
            string q = BusquedaPersonaRegistro?.Trim() ?? string.Empty;

            var filtradas = string.IsNullOrWhiteSpace(q)
                ? _todasLasPersonas.Take(15)
                : _todasLasPersonas.Where(p =>
                    $"{p.Nombre} {p.Apellidos}".Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    (p.NumeroCarnet ?? string.Empty).Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.PersonaId.ToString() == q).Take(15);

            PersonasDisponiblesRegistro.Clear();
            foreach (var p in filtradas.OrderBy(x => x.Nombre))
                PersonasDisponiblesRegistro.Add(new PersonaComboItem(p));

            if (abrirDropdown)
                MostrarResultadosPersona = PersonasDisponiblesRegistro.Count > 0;
        }

        private void AplicarFiltrosYPaginacion()
        {
            IEnumerable<UsuarioVisualItem> query = _todosLosUsuariosVisuales;

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                string q = TextoBusqueda.Trim();
                query = query.Where(u =>
                    u.IdUsuarioFormateado.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    u.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    u.CedulaIdentidad.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    u.EmailLogin.Contains(q, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(RolFiltroSeleccionado) && RolFiltroSeleccionado != "Todos los Roles")
            {
                query = query.Where(u => u.RolAsignado.Equals(RolFiltroSeleccionado, StringComparison.OrdinalIgnoreCase));
            }

            if (EstadoFiltroSeleccionado == "Activos")
                query = query.Where(u => u.EsActivo);
            else if (EstadoFiltroSeleccionado == "Inactivos")
                query = query.Where(u => !u.EsActivo);

            _usuariosFiltrados = query.ToList();

            int totalPaginas = Math.Max(1, (int)Math.Ceiling((double)_usuariosFiltrados.Count / TamanoPagina));
            if (_paginaActual > totalPaginas)
                _paginaActual = totalPaginas;

            var pagina = _usuariosFiltrados
                .Skip((_paginaActual - 1) * TamanoPagina)
                .Take(TamanoPagina)
                .ToList();

            UsuariosPaginados.Clear();
            foreach (var item in pagina)
                UsuariosPaginados.Add(item);

            OnPropertyChanged(nameof(TotalUsuarios));
            OnPropertyChanged(nameof(RangoMostrado));
            OnPropertyChanged(nameof(PaginaActualTexto));
        }

        // =========================================================
        // CRUD USUARIOS
        // =========================================================
        private async Task GuardarUsuarioAsync()
        {
            try
            {
                if (PersonaSeleccionadaRegistro == null || PersonaSeleccionadaRegistro.PersonaId <= 0)
                {
                    MessageBox.Show("Busque y seleccione una Persona Registrada de la lista desplegable.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(CorreoInstitucional))
                {
                    MessageBox.Show("El Correo Institucional es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!PerfilSeleccionadoRegistroId.HasValue || PerfilSeleccionadoRegistroId.Value <= 0)
                {
                    MessageBox.Show("Debe seleccionar un Rol / Perfil Asignado.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                string passwordFinal = string.IsNullOrWhiteSpace(PasswordUsuario) && _usuarioIdEdicion > 0
                    ? _passwordActualEdicion
                    : PasswordUsuario.Trim();

                if (string.IsNullOrWhiteSpace(passwordFinal))
                {
                    MessageBox.Show("Debe ingresar una contraseña para el usuario.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var entidad = new Usuarios(
                    _usuarioIdEdicion,
                    PersonaSeleccionadaRegistro.PersonaId,
                    PerfilSeleccionadoRegistroId.Value,
                    CorreoInstitucional.Trim(),
                    passwordFinal,
                    NuevoUsuarioActivo
                );

                if (_usuarioIdEdicion == 0)
                {
                    await _usuariosDao.Crear(entidad);
                    MessageBox.Show("Usuario creado y vinculado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _usuariosDao.Actualizar(entidad);
                    MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LimpiarFormulario();
                await CargarDatosAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Dominio", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarUsuarioParaEdicion(UsuarioVisualItem? item)
        {
            if (item == null) return;

            _usuarioIdEdicion = item.UsuarioId;
            _passwordActualEdicion = item.Entidad.Password;

            var persona = _todasLasPersonas.FirstOrDefault(p => p.PersonaId == item.PersonaId);
            PersonaSeleccionadaRegistro = persona != null ? new PersonaComboItem(persona) : null;

            CorreoInstitucional = item.EmailLogin;
            PerfilSeleccionadoRegistroId = item.PerfilId;
            PasswordUsuario = string.Empty;
            NuevoUsuarioActivo = item.EsActivo;

            OnPropertyChanged(nameof(TituloFormularioUsuario));
            OnPropertyChanged(nameof(TextoBotonGuardarUsuario));
        }

        private async Task CambiarEstadoUsuarioAsync(UsuarioVisualItem? item)
        {
            if (item == null) return;

            try
            {
                var u = item.Entidad;
                //bool nuevoEstado = !item.EsActivo; // <--- ESTA LÍNEA INVIERTE EL ESTADO AL PRESIONAR EL BOTÓN
                var actualizado = new Usuarios(
                    u.UsuarioId,
                    u.PersonaId,
                    u.PerfilId,
                    u.Correo,
                    u.Password,
                    item.EsActivo
                );

                await _usuariosDao.Actualizar(actualizado);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el estado del usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                await CargarDatosAsync();
            }
        }

        private async Task ResetearPasswordAsync(UsuarioVisualItem? item)
        {
            if (item == null) return;

            string nuevaClaveTemporal = $"Ueb{DateTime.Now:yyyy}!";
            var confirm = MessageBox.Show(
                $"¿Restablecer la contraseña de '{item.NombreCompleto}' ({item.EmailLogin}) a '{nuevaClaveTemporal}'?",
                "Restablecer Contraseña",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                var u = item.Entidad;
                var actualizado = new Usuarios(
                    u.UsuarioId,
                    u.PersonaId,
                    u.PerfilId,
                    u.Correo,
                    nuevaClaveTemporal,
                    u.Estado
                );

                await _usuariosDao.Actualizar(actualizado);
                MessageBox.Show($"Contraseña actualizada a: {nuevaClaveTemporal}", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al restablecer la contraseña: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EliminarUsuarioAsync(UsuarioVisualItem? item)
        {
            if (item == null) return;

            var confirm = MessageBox.Show(
                $"¿Está seguro de eliminar la cuenta de usuario '{item.EmailLogin}' ({item.NombreCompleto})?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                await _usuariosDao.Eliminar(item.UsuarioId);
                if (_usuarioIdEdicion == item.UsuarioId) LimpiarFormulario();
                MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el usuario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _usuarioIdEdicion = 0;
            _passwordActualEdicion = string.Empty;
            PersonaSeleccionadaRegistro = null;

            _actualizandoTextoBusqueda = true;
            BusquedaPersonaRegistro = string.Empty;
            _actualizandoTextoBusqueda = false;

            MostrarResultadosPersona = false;
            CorreoInstitucional = string.Empty;
            PasswordUsuario = string.Empty;
            MostrarPasswordPlano = false;
            NuevoUsuarioActivo = true;

            if (RolesDisponiblesRegistro.Count > 0)
                PerfilSeleccionadoRegistroId = RolesDisponiblesRegistro.First().PerfilId;

            OnPropertyChanged(nameof(TituloFormularioUsuario));
            OnPropertyChanged(nameof(TextoBotonGuardarUsuario));
        }

        // =========================================================
        // CLASES AUXILIARES
        // =========================================================
        public sealed class PersonaComboItem
        {
            public Persona Entidad { get; }
            public int PersonaId => Entidad.PersonaId;
            public string NombreCompleto => $"{Entidad.Nombre} {Entidad.Apellidos}".Trim();
            public string NumeroCarnet => string.IsNullOrWhiteSpace(Entidad.NumeroCarnet) ? "S/N" : Entidad.NumeroCarnet;
            public string TipoPersona => Entidad.TipoPersona ?? string.Empty;
            public string Correo => Entidad.Correo ?? string.Empty;
            public string DisplayTexto => $"{NombreCompleto} — CI: {NumeroCarnet}";
            public PersonaComboItem(Persona entidad) => Entidad = entidad;
            public override string ToString() => DisplayTexto;
        }

        public sealed class PerfilComboItem
        {
            public Perfil Entidad { get; }
            public int PerfilId => Entidad.PerfilId;
            public string Nombre => Entidad.Nombre;
            public PerfilComboItem(Perfil entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class UsuarioVisualItem
        {
            public Usuarios Entidad { get; }
            public int UsuarioId => Entidad.UsuarioId;
            public int PersonaId => Entidad.PersonaId;
            public int PerfilId => Entidad.PerfilId;

            public string IdUsuarioFormateado => $"USR-{Entidad.UsuarioId:D2}";
            public string NombreCompleto { get; }
            public string CedulaIdentidad { get; }
            public string Iniciales { get; }
            public string EmailLogin => Entidad.Correo ?? string.Empty;
            public string RolAsignado { get; }
            public string UltimoAccesoTexto => "Sincronizado";
            public bool EsActivo { get; set; }

            public UsuarioVisualItem(Usuarios usuario, Persona? persona, Perfil? perfil)
            {
                Entidad = usuario;
                EsActivo = usuario.Estado;

                if (persona != null)
                {
                    NombreCompleto = $"{persona.Nombre} {persona.Apellidos}".Trim();
                    CedulaIdentidad = string.IsNullOrWhiteSpace(persona.NumeroCarnet) ? "S/N" : persona.NumeroCarnet;

                    char c1 = !string.IsNullOrWhiteSpace(persona.Nombre) ? char.ToUpper(persona.Nombre[0]) : 'U';
                    char c2 = !string.IsNullOrWhiteSpace(persona.Apellidos) ? char.ToUpper(persona.Apellidos[0]) : 'S';
                    Iniciales = $"{c1}{c2}";
                }
                else
                {
                    NombreCompleto = $"Persona #{usuario.PersonaId}";
                    CedulaIdentidad = "N/A";
                    Iniciales = "US";
                }

                RolAsignado = perfil?.Nombre ?? $"Perfil #{usuario.PerfilId}";
            }
        }
    }
}