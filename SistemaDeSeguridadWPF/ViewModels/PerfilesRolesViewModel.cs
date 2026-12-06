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

        // =========================================================
        // 1. GESTIÓN DE ROLES (TblPerfiles) - CREAR / EDITAR
        // =========================================================
        private int _rolIdEdicion = 0;
        public string TextoBotonRol => _rolIdEdicion == 0 ? "+ Crear Rol" : "💾 Guardar Rol";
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

        private bool _nuevoRolEstado = true;
        public bool NuevoRolEstado
        {
            get => _nuevoRolEstado;
            set => SetProperty(ref _nuevoRolEstado, value);
        }

        // =========================================================
        // 2. GESTIÓN DE MÓDULOS (TblModulos) - CREAR / EDITAR
        // =========================================================
        private int _moduloIdEdicion = 0;
        public string TextoBotonModulo => _moduloIdEdicion == 0 ? "+ Crear Módulo" : "💾 Guardar Módulo";
        public Visibility CancelarModuloVisibility => _moduloIdEdicion == 0 ? Visibility.Collapsed : Visibility.Visible;

        private string _nuevoModuloNombre = string.Empty;
        public string NuevoModuloNombre
        {
            get => _nuevoModuloNombre;
            set => SetProperty(ref _nuevoModuloNombre, value);
        }

        private bool _nuevoModuloEstado = true;
        public bool NuevoModuloEstado
        {
            get => _nuevoModuloEstado;
            set => SetProperty(ref _nuevoModuloEstado, value);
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
                var rol = Roles.FirstOrDefault(r => r.PerfilId == PerfilSeleccionadoId);
                return rol != null
                    ? $"Configurando permisos para: {rol.Nombre} (ID: {rol.PerfilId})"
                    : "Seleccione un rol para asignar permisos";
            }
        }

        // =========================================================
        // COLECCIONES
        // =========================================================
        public ObservableCollection<RolItem> Roles { get; } = new();
        public ObservableCollection<ModuloItem> Modulos { get; } = new();
        public ObservableCollection<PermisoMatrizItem> MatrizPermisos { get; } = new();

        // =========================================================
        // COMANDOS
        // =========================================================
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

                Roles.Clear();
                foreach (var p in perfilesApi.OrderBy(x => x.PerfilId))
                    Roles.Add(new RolItem(p));

                Modulos.Clear();
                foreach (var m in modulosApi.OrderBy(x => x.ModuloId))
                    Modulos.Add(new ModuloItem(m));

                if (idPrevio.HasValue && Roles.Any(r => r.PerfilId == idPrevio.Value))
                    PerfilSeleccionadoId = idPrevio.Value;
                else if (Roles.Count > 0)
                    PerfilSeleccionadoId = Roles.First().PerfilId;
                else
                    PerfilSeleccionadoId = null;

                ReconstruirMatrizPermisos();
                OnPropertyChanged(nameof(RolSeleccionadoResumen));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar perfiles, módulos y permisos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

                var entidad = new Perfil(
                    _rolIdEdicion,
                    NuevoRolNombre.Trim(),
                    NuevoRolEstado,
                    NuevoRolDescripcion.Trim()
                );

                if (_rolIdEdicion == 0)
                {
                    await _perfilesDao.Crear(entidad);
                    MessageBox.Show("Rol creado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _perfilesDao.Actualizar(entidad);
                    MessageBox.Show("Rol actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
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
            _rolIdEdicion = item.PerfilId;
            NuevoRolNombre = item.Nombre;
            NuevoRolDescripcion = item.Descripcion;
            NuevoRolEstado = item.Estado;
            OnPropertyChanged(nameof(TextoBotonRol));
            OnPropertyChanged(nameof(CancelarRolVisibility));
        }

        private void LimpiarFormularioRol()
        {
            _rolIdEdicion = 0;
            NuevoRolNombre = string.Empty;
            NuevoRolDescripcion = string.Empty;
            NuevoRolEstado = true;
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

                var entidad = new Modulo(
                    _moduloIdEdicion,
                    NuevoModuloNombre.Trim(),
                    NuevoModuloEstado
                );

                if (_moduloIdEdicion == 0)
                {
                    await _modulosDao.Crear(entidad);
                    MessageBox.Show("Módulo registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _modulosDao.Actualizar(entidad);
                    MessageBox.Show("Módulo actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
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
            _moduloIdEdicion = item.ModuloId;
            NuevoModuloNombre = item.Nombre;
            NuevoModuloEstado = item.Estado;
            OnPropertyChanged(nameof(TextoBotonModulo));
            OnPropertyChanged(nameof(CancelarModuloVisibility));
        }

        private void LimpiarFormularioModulo()
        {
            _moduloIdEdicion = 0;
            NuevoModuloNombre = string.Empty;
            NuevoModuloEstado = true;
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
            MatrizPermisos.Clear();

            if (!PerfilSeleccionadoId.HasValue || PerfilSeleccionadoId.Value <= 0)
                return;

            int perfilId = PerfilSeleccionadoId.Value;

            foreach (var mod in Modulos)
            {
                var permisoExistente = _todosLosPermisos.FirstOrDefault(
                    x => x.PerfilId == perfilId && x.ModuloId == mod.ModuloId);

                MatrizPermisos.Add(new PermisoMatrizItem(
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
        }

        private void AlternarTodos()
        {
            if (MatrizPermisos.Count == 0) return;

            bool activarTodos = MatrizPermisos.Any(m =>
                !m.PuedeVer || !m.PuedeCrear || !m.PuedeEditar || !m.PuedeEliminar);

            foreach (var fila in MatrizPermisos)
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

            if (MatrizPermisos.Count == 0)
            {
                MessageBox.Show("No hay módulos registrados para asignar permisos.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                foreach (var fila in MatrizPermisos)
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
            public RolItem(Perfil entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class ModuloItem
        {
            public Modulo Entidad { get; }
            public int ModuloId => Entidad.ModuloId;
            public string Nombre => Entidad.Nombre;
            public bool Estado => Entidad.Estado;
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