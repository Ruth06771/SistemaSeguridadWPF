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
    public class PerfilesRolesViewModel : ViewModelBase
    {
        private readonly IPerfilesDao _perfilesDao;
        private readonly IModulosDao _modulosDao;
        private readonly IPermisosDao _permisosDao;

        private List<Permiso> _todosLosPermisos = new();
        private List<RolItem> _todosLosRoles = new();
        private List<ModuloItem> _todosLosModulos = new();
        private List<PermisoMatrizItem> _todaLaMatriz = new();

        private List<RolItem> _rolesFiltrados = new();
        private List<ModuloItem> _modulosFiltrados = new();
        private List<PermisoMatrizItem> _matrizFiltrada = new();

        private const int PageSize = 6;
        private int _paginaRoles = 1;
        private int _paginaModulos = 1;
        private int _paginaPermisos = 1;

        // =========================================================
        // 0. NAVEGACIÓN POR PESTAÑAS (1=Roles, 2=Módulos, 3=Permisos)
        // =========================================================
        private int _seccionActiva = 1;
        public int SeccionActiva
        {
            get => _seccionActiva;
            set
            {
                if (SetProperty(ref _seccionActiva, value))
                {
                    OnPropertyChanged(nameof(EsSeccionRoles));
                    OnPropertyChanged(nameof(EsSeccionModulos));
                    OnPropertyChanged(nameof(EsSeccionPermisos));
                    ActualizarEstadoPaginacion();
                }
            }
        }

        public bool EsSeccionRoles => SeccionActiva == 1;
        public bool EsSeccionModulos => SeccionActiva == 2;
        public bool EsSeccionPermisos => SeccionActiva == 3;

        private string _statusMessage = "Perfiles y roles cargados correctamente.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        // =========================================================
        // 1. GESTIÓN DE ROLES (TblPerfiles) - CREAR / EDITAR
        // =========================================================
        private int _rolIdEdicion = 0;
        public string TextoBotonRol => _rolIdEdicion == 0 ? "Guardar Rol" : "Actualizar Rol";
        public Visibility CancelarRolVisibility => _rolIdEdicion == 0 ? Visibility.Collapsed : Visibility.Visible;

        private string _nuevoRolNombre = string.Empty;
        public string NuevoRolNombre
        {
            get => _nuevoRolNombre;
            set => SetProperty(ref _nuevoRolNombre, value);
        }

        private string _nuevoRolDescripcion = string.Empty;
        public string NuevoRolDescripcion
        {
            get => _nuevoRolDescripcion;
            set => SetProperty(ref _nuevoRolDescripcion, value);
        }

        public ObservableCollection<string> EstadosOpciones { get; } = new() { "Activo", "Inactivo" };

        private string _nuevoRolEstadoTexto = "Activo";
        public string NuevoRolEstadoTexto
        {
            get => _nuevoRolEstadoTexto;
            set => SetProperty(ref _nuevoRolEstadoTexto, value);
        }

        // =========================================================
        // 2. GESTIÓN DE MÓDULOS (TblModulos) - CREAR / EDITAR
        // =========================================================
        private int _moduloIdEdicion = 0;
        public string TextoBotonModulo => _moduloIdEdicion == 0 ? "Guardar Módulo" : "Actualizar Módulo";
        public Visibility CancelarModuloVisibility => _moduloIdEdicion == 0 ? Visibility.Collapsed : Visibility.Visible;

        private string _nuevoModuloNombre = string.Empty;
        public string NuevoModuloNombre
        {
            get => _nuevoModuloNombre;
            set => SetProperty(ref _nuevoModuloNombre, value);
        }

        private string _nuevoModuloEstadoTexto = "Activo";
        public string NuevoModuloEstadoTexto
        {
            get => _nuevoModuloEstadoTexto;
            set => SetProperty(ref _nuevoModuloEstadoTexto, value);
        }

        // =========================================================
        // 3. SELECCIÓN DE ROL Y MATRIZ DE PERMISOS (TblPermisos)
        // =========================================================
        private int? _perfilSeleccionadoId;
        public int? PerfilSeleccionadoId
        {
            get => _perfilSeleccionadoId;
            set
            {
                if (SetProperty(ref _perfilSeleccionadoId, value))
                {
                    ReconstruirMatrizPermisos();
                    OnPropertyChanged(nameof(RolSeleccionadoResumen));
                }
            }
        }

        public string RolSeleccionadoResumen
        {
            get
            {
                var rol = _todosLosRoles.FirstOrDefault(r => r.PerfilId == PerfilSeleccionadoId);
                return rol != null
                    ? $"Configurando permisos para: {rol.Nombre} (ID: {rol.PerfilId})"
                    : "Seleccione un rol para asignar permisos";
            }
        }

        // =========================================================
        // BUSCADORES Y PAGINACIÓN
        // =========================================================
        private string _searchRoles = string.Empty;
        public string SearchRoles
        {
            get => _searchRoles;
            set
            {
                if (SetProperty(ref _searchRoles, value))
                {
                    _paginaRoles = 1;
                    AplicarFiltroYPaginacionRoles();
                    ActualizarEstadoPaginacion();
                }
            }
        }

        private string _searchModulos = string.Empty;
        public string SearchModulos
        {
            get => _searchModulos;
            set
            {
                if (SetProperty(ref _searchModulos, value))
                {
                    _paginaModulos = 1;
                    AplicarFiltroYPaginacionModulos();
                    ActualizarEstadoPaginacion();
                }
            }
        }

        private string _searchPermisos = string.Empty;
        public string SearchPermisos
        {
            get => _searchPermisos;
            set
            {
                if (SetProperty(ref _searchPermisos, value))
                {
                    _paginaPermisos = 1;
                    AplicarFiltroYPaginacionPermisos();
                    ActualizarEstadoPaginacion();
                }
            }
        }

        public string TotalRolesTexto => $"Total Registros: {_rolesFiltrados.Count:D2}";
        public string TotalModulosTexto => $"Módulos Registrados: {_modulosFiltrados.Count:D2}";
        public string TotalPermisosTexto => $"Módulos en Matriz: {_matrizFiltrada.Count:D2}";

        private int PaginaActual => SeccionActiva switch
        {
            1 => _paginaRoles,
            2 => _paginaModulos,
            3 => _paginaPermisos,
            _ => 1
        };

        private int TotalPaginasActual => SeccionActiva switch
        {
            1 => Math.Max(1, (int)Math.Ceiling(_rolesFiltrados.Count / (double)PageSize)),
            2 => Math.Max(1, (int)Math.Ceiling(_modulosFiltrados.Count / (double)PageSize)),
            3 => Math.Max(1, (int)Math.Ceiling(_matrizFiltrada.Count / (double)PageSize)),
            _ => 1
        };

        public bool PuedeRetrocederPagina => PaginaActual > 1;
        public bool PuedeAvanzarPagina => PaginaActual < TotalPaginasActual;
        public string TextoPaginacionActual => $"Página {PaginaActual} de {TotalPaginasActual}";

        // =========================================================
        // COLECCIONES PARA LA VISTA
        // =========================================================
        public ObservableCollection<RolItem> RolesCombo { get; } = new();
        public ObservableCollection<RolItem> Roles { get; } = new();
        public ObservableCollection<ModuloItem> Modulos { get; } = new();
        public ObservableCollection<PermisoMatrizItem> MatrizPermisos { get; } = new();

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand CambiarSeccionCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        public ICommand GuardarRolCommand { get; }
        public ICommand EditarRolCommand { get; }
        public ICommand CancelarEdicionRolCommand { get; }
        public ICommand AlternarEstadoRolCommand { get; }
        public ICommand EliminarRolCommand { get; }

        public ICommand GuardarModuloCommand { get; }
        public ICommand EditarModuloCommand { get; }
        public ICommand CancelarEdicionModuloCommand { get; }
        public ICommand AlternarEstadoModuloCommand { get; }
        public ICommand EliminarModuloCommand { get; }

        public ICommand AlternarTodosPermisosCommand { get; }
        public ICommand GuardarPermisosCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public PerfilesRolesViewModel(
            IPerfilesDao perfilesDao,
            IModulosDao modulosDao,
            IPermisosDao permisosDao)
        {
            _perfilesDao = perfilesDao ?? throw new ArgumentNullException(nameof(perfilesDao));
            _modulosDao = modulosDao ?? throw new ArgumentNullException(nameof(modulosDao));
            _permisosDao = permisosDao ?? throw new ArgumentNullException(nameof(permisosDao));

            CambiarSeccionCommand = new RelayCommand(p =>
            {
                if (p is string s && int.TryParse(s, out int sec))
                    SeccionActiva = sec;
            });

            PaginaAnteriorCommand = new RelayCommand(_ => CambiarPagina(-1));
            PaginaSiguienteCommand = new RelayCommand(_ => CambiarPagina(1));

            // Comandos Roles
            GuardarRolCommand = new AsyncRelayCommand(_ => GuardarRolAsync());
            EditarRolCommand = new RelayCommand(p => CargarRolParaEdicion(p as RolItem));
            CancelarEdicionRolCommand = new RelayCommand(_ => LimpiarFormularioRol());
            AlternarEstadoRolCommand = new AsyncRelayCommand(p => AlternarEstadoRolAsync(p as RolItem));
            EliminarRolCommand = new AsyncRelayCommand(p => EliminarRolAsync(p as RolItem));

            // Comandos Módulos
            GuardarModuloCommand = new AsyncRelayCommand(_ => GuardarModuloAsync());
            EditarModuloCommand = new RelayCommand(p => CargarModuloParaEdicion(p as ModuloItem));
            CancelarEdicionModuloCommand = new RelayCommand(_ => LimpiarFormularioModulo());
            AlternarEstadoModuloCommand = new AsyncRelayCommand(p => AlternarEstadoModuloAsync(p as ModuloItem));
            EliminarModuloCommand = new AsyncRelayCommand(p => EliminarModuloAsync(p as ModuloItem));

            // Comandos Matriz
            AlternarTodosPermisosCommand = new RelayCommand(_ => AlternarTodos());
            GuardarPermisosCommand = new AsyncRelayCommand(_ => GuardarPermisosAsync());

            _ = CargarTodoAsync();
        }

        private void CambiarPagina(int delta)
        {
            switch (SeccionActiva)
            {
                case 1:
                    _paginaRoles = Math.Clamp(_paginaRoles + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionRoles();
                    break;
                case 2:
                    _paginaModulos = Math.Clamp(_paginaModulos + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionModulos();
                    break;
                case 3:
                    _paginaPermisos = Math.Clamp(_paginaPermisos + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionPermisos();
                    break;
            }
            ActualizarEstadoPaginacion();
        }

        private void ActualizarEstadoPaginacion()
        {
            OnPropertyChanged(nameof(TotalRolesTexto));
            OnPropertyChanged(nameof(TotalModulosTexto));
            OnPropertyChanged(nameof(TotalPermisosTexto));
            OnPropertyChanged(nameof(TextoPaginacionActual));
            OnPropertyChanged(nameof(PuedeRetrocederPagina));
            OnPropertyChanged(nameof(PuedeAvanzarPagina));
        }

        // =========================================================
        // CARGA GENERAL DESDE BACKEND
        // =========================================================
        public async Task CargarTodoAsync()
        {
            try
            {
                var perfilesApi = await _perfilesDao.ObtenerTodos();
                var modulosApi = await _modulosDao.ObtenerTodos();
                _todosLosPermisos = await _permisosDao.ObtenerTodos();

                int? idPrevio = PerfilSeleccionadoId;

                _todosLosRoles = perfilesApi
                    .OrderBy(x => x.PerfilId)
                    .Select(p => new RolItem(p))
                    .ToList();

                _todosLosModulos = modulosApi
                    .OrderBy(x => x.ModuloId)
                    .Select(m => new ModuloItem(m))
                    .ToList();

                RolesCombo.Clear();
                foreach (var r in _todosLosRoles)
                    RolesCombo.Add(r);

                AplicarFiltroYPaginacionRoles();
                AplicarFiltroYPaginacionModulos();

                if (idPrevio.HasValue && _todosLosRoles.Any(r => r.PerfilId == idPrevio.Value))
                    PerfilSeleccionadoId = idPrevio.Value;
                else if (_todosLosRoles.Count > 0)
                    PerfilSeleccionadoId = _todosLosRoles.First().PerfilId;
                else
                    PerfilSeleccionadoId = null;

                ReconstruirMatrizPermisos();
                OnPropertyChanged(nameof(RolSeleccionadoResumen));
                ActualizarEstadoPaginacion();
                StatusMessage = "Perfiles y roles cargados correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al cargar datos: {ex.Message}";
                MessageBox.Show($"Error al cargar perfiles, módulos y permisos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AplicarFiltroYPaginacionRoles()
        {
            string q = _searchRoles?.Trim() ?? string.Empty;
            _rolesFiltrados = _todosLosRoles
                .Where(r => string.IsNullOrEmpty(q) ||
                            r.PerfilId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            r.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            r.Descripcion.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_rolesFiltrados.Count / (double)PageSize));
            if (_paginaRoles > totalPags) _paginaRoles = totalPags;

            Roles.Clear();
            foreach (var item in _rolesFiltrados.Skip((_paginaRoles - 1) * PageSize).Take(PageSize))
                Roles.Add(item);
        }

        private void AplicarFiltroYPaginacionModulos()
        {
            string q = _searchModulos?.Trim() ?? string.Empty;
            _modulosFiltrados = _todosLosModulos
                .Where(m => string.IsNullOrEmpty(q) ||
                            m.ModuloId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            m.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_modulosFiltrados.Count / (double)PageSize));
            if (_paginaModulos > totalPags) _paginaModulos = totalPags;

            Modulos.Clear();
            foreach (var item in _modulosFiltrados.Skip((_paginaModulos - 1) * PageSize).Take(PageSize))
                Modulos.Add(item);
        }

        // =========================================================
        // 1. CRUD ROLES (CREAR, EDITAR, ESTADO, ELIMINAR)
        // =========================================================
        private async Task GuardarRolAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NuevoRolNombre))
                {
                    MessageBox.Show("El nombre del rol es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool estadoBool = NuevoRolEstadoTexto == "Activo";

                var entidad = new Perfil(
                    _rolIdEdicion,
                    NuevoRolNombre.Trim(),
                    estadoBool,
                    NuevoRolDescripcion.Trim()
                );

                if (_rolIdEdicion == 0)
                {
                    await _perfilesDao.Crear(entidad);
                    StatusMessage = "Rol creado correctamente.";
                }
                else
                {
                    await _perfilesDao.Actualizar(entidad);
                    StatusMessage = "Rol actualizado correctamente.";
                }

                LimpiarFormularioRol();
                await CargarTodoAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Dominio", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el rol: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarRolParaEdicion(RolItem? item)
        {
            if (item == null) return;
            SeccionActiva = 1;
            _rolIdEdicion = item.PerfilId;
            NuevoRolNombre = item.Nombre;
            NuevoRolDescripcion = item.Entidad.Descripcion ?? string.Empty;
            NuevoRolEstadoTexto = item.Estado ? "Activo" : "Inactivo";
            OnPropertyChanged(nameof(TextoBotonRol));
            OnPropertyChanged(nameof(CancelarRolVisibility));
        }

        private void LimpiarFormularioRol()
        {
            _rolIdEdicion = 0;
            NuevoRolNombre = string.Empty;
            NuevoRolDescripcion = string.Empty;
            NuevoRolEstadoTexto = "Activo";
            OnPropertyChanged(nameof(TextoBotonRol));
            OnPropertyChanged(nameof(CancelarRolVisibility));
        }

        private async Task AlternarEstadoRolAsync(RolItem? item)
        {
            if (item == null) return;
            try
            {
                var p = item.Entidad;
                var actualizado = new Perfil(p.PerfilId, p.Nombre, !p.Estado, p.Descripcion);
                await _perfilesDao.Actualizar(actualizado);
                await CargarTodoAsync();
                StatusMessage = $"Estado del rol '{p.Nombre}' actualizado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado del rol: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EliminarRolAsync(RolItem? item)
        {
            if (item == null) return;

            var resp = MessageBox.Show(
                $"¿Eliminar el rol '{item.Nombre}' (ID: {item.PerfilId})?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resp != MessageBoxResult.Yes) return;

            try
            {
                await _perfilesDao.Eliminar(item.PerfilId);
                if (_rolIdEdicion == item.PerfilId) LimpiarFormularioRol();
                await CargarTodoAsync();
                StatusMessage = "Rol eliminado correctamente.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el rol (verifique que no tenga usuarios o permisos asociados): {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // 2. CRUD MÓDULOS (CREAR, EDITAR, ESTADO, ELIMINAR)
        // =========================================================
        private async Task GuardarModuloAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NuevoModuloNombre))
                {
                    MessageBox.Show("El nombre del módulo es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool estadoBool = NuevoModuloEstadoTexto == "Activo";

                var entidad = new Modulo(
                    _moduloIdEdicion,
                    NuevoModuloNombre.Trim(),
                    estadoBool
                );

                if (_moduloIdEdicion == 0)
                {
                    await _modulosDao.Crear(entidad);
                    StatusMessage = "Módulo registrado correctamente.";
                }
                else
                {
                    await _modulosDao.Actualizar(entidad);
                    StatusMessage = "Módulo actualizado correctamente.";
                }

                LimpiarFormularioModulo();
                await CargarTodoAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Dominio", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el módulo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarModuloParaEdicion(ModuloItem? item)
        {
            if (item == null) return;
            SeccionActiva = 2;
            _moduloIdEdicion = item.ModuloId;
            NuevoModuloNombre = item.Nombre;
            NuevoModuloEstadoTexto = item.Estado ? "Activo" : "Inactivo";
            OnPropertyChanged(nameof(TextoBotonModulo));
            OnPropertyChanged(nameof(CancelarModuloVisibility));
        }

        private void LimpiarFormularioModulo()
        {
            _moduloIdEdicion = 0;
            NuevoModuloNombre = string.Empty;
            NuevoModuloEstadoTexto = "Activo";
            OnPropertyChanged(nameof(TextoBotonModulo));
            OnPropertyChanged(nameof(CancelarModuloVisibility));
        }

        private async Task AlternarEstadoModuloAsync(ModuloItem? item)
        {
            if (item == null) return;
            try
            {
                var m = item.Entidad;
                var actualizado = new Modulo(m.ModuloId, m.Nombre, !m.Estado);
                await _modulosDao.Actualizar(actualizado);
                await CargarTodoAsync();
                StatusMessage = $"Estado del módulo '{m.Nombre}' actualizado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado del módulo: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EliminarModuloAsync(ModuloItem? item)
        {
            if (item == null) return;

            var resp = MessageBox.Show(
                $"¿Eliminar el módulo '{item.Nombre}' (ID: {item.ModuloId})?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resp != MessageBoxResult.Yes) return;

            try
            {
                await _modulosDao.Eliminar(item.ModuloId);
                if (_moduloIdEdicion == item.ModuloId) LimpiarFormularioModulo();
                await CargarTodoAsync();
                StatusMessage = "Módulo eliminado correctamente.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo eliminar el módulo (verifique que no tenga permisos asociados): {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // 3. MATRIZ DE PERMISOS (ROL + MÓDULOS)
        // =========================================================
        private void ReconstruirMatrizPermisos()
        {
            _todaLaMatriz.Clear();
            MatrizPermisos.Clear();

            if (!PerfilSeleccionadoId.HasValue || PerfilSeleccionadoId.Value <= 0)
            {
                ActualizarEstadoPaginacion();
                return;
            }

            int perfilId = PerfilSeleccionadoId.Value;

            foreach (var mod in _todosLosModulos)
            {
                var permisoExistente = _todosLosPermisos.FirstOrDefault(
                    x => x.PerfilId == perfilId && x.ModuloId == mod.ModuloId);

                _todaLaMatriz.Add(new PermisoMatrizItem(
                    permisoId: permisoExistente?.PermisoId ?? 0,
                    perfilId: perfilId,
                    moduloId: mod.ModuloId,
                    moduloNombre: mod.Nombre,
                    moduloActivo: mod.Estado,
                    puedeVer: permisoExistente?.PuedeVer ?? false,
                    puedeCrear: permisoExistente?.PuedeCrear ?? false,
                    puedeEditar: permisoExistente?.PuedeEditar ?? false,
                    puedeEliminar: permisoExistente?.PuedeEliminar ?? false
                ));
            }

            _paginaPermisos = 1;
            AplicarFiltroYPaginacionPermisos();
            ActualizarEstadoPaginacion();
        }

        private void AplicarFiltroYPaginacionPermisos()
        {
            string q = _searchPermisos?.Trim() ?? string.Empty;
            _matrizFiltrada = _todaLaMatriz
                .Where(p => string.IsNullOrEmpty(q) ||
                            p.ModuloNombre.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_matrizFiltrada.Count / (double)PageSize));
            if (_paginaPermisos > totalPags) _paginaPermisos = totalPags;

            MatrizPermisos.Clear();
            foreach (var item in _matrizFiltrada.Skip((_paginaPermisos - 1) * PageSize).Take(PageSize))
                MatrizPermisos.Add(item);
        }

        private void AlternarTodos()
        {
            if (_todaLaMatriz.Count == 0) return;

            bool activarTodos = _todaLaMatriz.Any(m =>
                !m.PuedeVer || !m.PuedeCrear || !m.PuedeEditar || !m.PuedeEliminar);

            foreach (var fila in _todaLaMatriz)
            {
                fila.PuedeVer = activarTodos;
                fila.PuedeCrear = activarTodos;
                fila.PuedeEditar = activarTodos;
                fila.PuedeEliminar = activarTodos;
            }
        }

        private async Task GuardarPermisosAsync()
        {
            if (!PerfilSeleccionadoId.HasValue || PerfilSeleccionadoId.Value <= 0)
            {
                MessageBox.Show("Seleccione un Rol antes de guardar permisos.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_todaLaMatriz.Count == 0)
            {
                MessageBox.Show("No hay módulos registrados para asignar permisos.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                foreach (var fila in _todaLaMatriz)
                {
                    var entidad = new Permiso(
                        fila.PermisoId,
                        fila.PerfilId,
                        fila.ModuloId,
                        fila.PuedeVer,
                        fila.PuedeCrear,
                        fila.PuedeEditar,
                        fila.PuedeEliminar
                    );

                    if (fila.PermisoId == 0)
                        await _permisosDao.Crear(entidad);
                    else
                        await _permisosDao.Actualizar(entidad);
                }

                await CargarTodoAsync();
                StatusMessage = "Permisos actualizados correctamente.";
                MessageBox.Show("Permisos actualizados correctamente en la base de datos.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar los permisos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // CLASES AUXILIARES
        // =========================================================
        public sealed class RolItem
        {
            public Perfil Entidad { get; }
            public int PerfilId => Entidad.PerfilId;
            public string Nombre => Entidad.Nombre;
            public string Descripcion => string.IsNullOrWhiteSpace(Entidad.Descripcion) ? "Sin descripción" : Entidad.Descripcion;
            public bool Estado => Entidad.Estado;
            public string EstadoTexto => Estado ? "Activo" : "Inactivo";
            public RolItem(Perfil entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class ModuloItem
        {
            public Modulo Entidad { get; }
            public int ModuloId => Entidad.ModuloId;
            public string Nombre => Entidad.Nombre;
            public bool Estado => Entidad.Estado;
            public string EstadoTexto => Estado ? "Activo" : "Inactivo";
            public ModuloItem(Modulo entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class PermisoMatrizItem : ViewModelBase
        {
            public int PermisoId { get; }
            public int PerfilId { get; }
            public int ModuloId { get; }
            public string ModuloNombre { get; }
            public bool ModuloActivo { get; }

            private bool _puedeVer;
            public bool PuedeVer
            {
                get => _puedeVer;
                set => SetProperty(ref _puedeVer, value);
            }

            private bool _puedeCrear;
            public bool PuedeCrear
            {
                get => _puedeCrear;
                set => SetProperty(ref _puedeCrear, value);
            }

            private bool _puedeEditar;
            public bool PuedeEditar
            {
                get => _puedeEditar;
                set => SetProperty(ref _puedeEditar, value);
            }

            private bool _puedeEliminar;
            public bool PuedeEliminar
            {
                get => _puedeEliminar;
                set => SetProperty(ref _puedeEliminar, value);
            }

            public PermisoMatrizItem(
                int permisoId,
                int perfilId,
                int moduloId,
                string moduloNombre,
                bool moduloActivo,
                bool puedeVer,
                bool puedeCrear,
                bool puedeEditar,
                bool puedeEliminar)
            {
                PermisoId = permisoId;
                PerfilId = perfilId;
                ModuloId = moduloId;
                ModuloNombre = moduloNombre;
                ModuloActivo = moduloActivo;
                _puedeVer = puedeVer;
                _puedeCrear = puedeCrear;
                _puedeEditar = puedeEditar;
                _puedeEliminar = puedeEliminar;
            }
        }
    }
}