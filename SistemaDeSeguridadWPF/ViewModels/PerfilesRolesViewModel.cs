
using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class PerfilesRolesViewModel : ViewModelBase
    {
        // =====================================================
        // 1. DAO
        // =====================================================
        // Permiten comunicarnos con los controladores de la API.

        private readonly IPerfilesDao _perfilesDao;
        private readonly IPermisosDao _permisosDao;
        private readonly IModulosDao _modulosDao;

        // =====================================================
        // 2. DATOS ORIGINALES DEL BACKEND
        // =====================================================

        private List<Perfil> _perfiles = new();
        private List<Permiso> _permisos = new();
        private List<Modulo> _modulos = new();

        // =====================================================
        // 3. COLECCIÓN DE ROLES PARA EL XAML
        // =====================================================
        // Cada elemento contiene un perfil y sus módulos.

        public ObservableCollection<PerfilRolItem> RolesConPermisos
        { get; } = new();

        // =====================================================
        // 4. ESTADO DE CARGA
        // =====================================================

        private bool _cargando;

        public bool Cargando
        {
            get => _cargando;
            set => SetProperty(ref _cargando, value);
        }

        private string _mensajeEstado =
            "Esperando conexión con el servidor...";

        public string MensajeEstado
        {
            get => _mensajeEstado;
            set => SetProperty(ref _mensajeEstado, value);
        }

        // =====================================================
        // 5. FORMULARIO DE NUEVO ROL
        // =====================================================

        private bool _mostrarFormularioNuevoRol;

        public bool MostrarFormularioNuevoRol
        {
            get => _mostrarFormularioNuevoRol;
            set => SetProperty(
                ref _mostrarFormularioNuevoRol, value);
        }

        private string _nombreNuevoRol = "";

        public string NombreNuevoRol
        {
            get => _nombreNuevoRol;
            set => SetProperty(ref _nombreNuevoRol, value);
        }

        private string _descripcionNuevoRol = "";

        public string DescripcionNuevoRol
        {
            get => _descripcionNuevoRol;
            set => SetProperty(
                ref _descripcionNuevoRol, value);
        }

        // =====================================================
        // 6. COMANDOS
        // =====================================================

        public RelayCommand ToggleFormularioNuevoRolCommand
        { get; }

        public RelayCommand CerrarFormularioNuevoRolCommand
        { get; }

        public RelayCommand CancelarNuevoRolCommand
        { get; }

        public RelayCommand AlternarExpandirTodosCommand
        { get; }

        public AsyncRelayCommand GuardarNuevoRolCommand
        { get; }

        public AsyncRelayCommand GuardarPermisosCommand
        { get; }

        public AsyncRelayCommand RecargarDatosCommand
        { get; }

        // =====================================================
        // 7. CONSTRUCTOR
        // =====================================================

        public PerfilesRolesViewModel(
            IPerfilesDao perfilesDao,
            IPermisosDao permisosDao,
            IModulosDao modulosDao)
        {
            // Recibimos las implementaciones reales de los DAO.
            _perfilesDao = perfilesDao;
            _permisosDao = permisosDao;
            _modulosDao = modulosDao;

            // Abrir y cerrar formulario.
            ToggleFormularioNuevoRolCommand =
                new RelayCommand(_ =>
                {
                    MostrarFormularioNuevoRol =
                        !MostrarFormularioNuevoRol;
                });

            // Cerrar formulario.
            CerrarFormularioNuevoRolCommand =
                new RelayCommand(_ => LimpiarFormulario());

            // Cancelar creación.
            CancelarNuevoRolCommand =
                new RelayCommand(_ => LimpiarFormulario());

            // Expandir o contraer todos los perfiles.
            AlternarExpandirTodosCommand =
                new RelayCommand(_ => AlternarExpandirTodos());

            // Crear nuevo perfil.
            GuardarNuevoRolCommand =
                new AsyncRelayCommand(
                    async _ => await CrearNuevoRolAsync(),
                    _ => !Cargando);

            // Guardar los permisos de todos los perfiles.
            GuardarPermisosCommand =
                new AsyncRelayCommand(
                    async _ => await GuardarPermisosAsync(),
                    _ => !Cargando);

            // Volver a consultar la API.
            RecargarDatosCommand =
                new AsyncRelayCommand(
                    async _ => await CargarDatosAsync(),
                    _ => !Cargando);

            // Carga inicial automática.
            _ = CargarDatosAsync();
        }

        // =====================================================
        // 8. CONSULTAR PERFILES, MÓDULOS Y PERMISOS
        // =====================================================

        public async Task CargarDatosAsync()
        {
            if (Cargando)
                return;

            Cargando = true;

            MensajeEstado =
                "Consultando perfiles, módulos y permisos...";

            // Guardamos cuáles estaban expandidos.
            var rolesAbiertos = RolesConPermisos
                .Where(r => r.EstaExpandido)
                .Select(r => r.PerfilId)
                .ToHashSet();

            try
            {
                // Consultamos los tres DAO en paralelo.
                var perfilesTask =
                    _perfilesDao.ObtenerTodos();

                var modulosTask =
                    _modulosDao.ObtenerTodos();

                var permisosTask =
                    _permisosDao.ObtenerTodos();

                await Task.WhenAll(
                    perfilesTask,
                    modulosTask,
                    permisosTask
                );

                // Recuperamos las respuestas.
                _perfiles = await perfilesTask;
                _modulos = await modulosTask;
                _permisos = await permisosTask;

                // Validación de respuesta.
                if (_perfiles == null)
                    throw new Exception(
                        "La API no devolvió los perfiles.");

                if (_modulos == null)
                    throw new Exception(
                        "La API no devolvió los módulos.");

                if (_permisos == null)
                    throw new Exception(
                        "La API no devolvió los permisos.");

                // Limpiamos los datos anteriores.
                RolesConPermisos.Clear();

                // No filtramos los perfiles por estado.
                // Queremos visualizar activos e inactivos.
                var perfilesOrdenados = _perfiles
                    .OrderBy(p => p.Nombre)
                    .ToList();

                // Solo utilizamos módulos activos.
                var modulosActivos = _modulos
                    .Where(m => m.Estado)
                    .OrderBy(m => m.Nombre)
                    .ToList();

                // Creamos una fila por cada perfil.
                foreach (var perfil in perfilesOrdenados)
                {
                    var rol = new PerfilRolItem(
                        perfil.PerfilId,
                        perfil.Nombre,
                        perfil.Descripcion,
                        perfil.Estado
                    );

                    // Recuperamos el estado de expansión.
                    rol.EstaExpandido =
                        rolesAbiertos.Contains(perfil.PerfilId);

                    // Agregamos todos los módulos activos.
                    foreach (var modulo in modulosActivos)
                    {
                        // Buscamos el permiso correspondiente.
                        var permiso = _permisos.FirstOrDefault(p =>
                            p.PerfilId == perfil.PerfilId &&
                            p.ModuloId == modulo.ModuloId
                        );

                        // Si no existe, se muestran todos
                        // los permisos desactivados.
                        var moduloItem = new ModuloPermisoItem(
                            permiso?.PermisoId ?? 0,
                            perfil.PerfilId,
                            modulo.ModuloId,
                            modulo.Nombre,
                            permiso?.PuedeVer ?? false,
                            permiso?.PuedeCrear ?? false,
                            permiso?.PuedeEditar ?? false,
                            permiso?.PuedeEliminar ?? false
                        );

                        rol.Modulos.Add(moduloItem);
                    }

                    // Agregamos el perfil a la interfaz.
                    RolesConPermisos.Add(rol);
                }

                MensajeEstado =
                    $"Conexión correcta. " +
                    $"{RolesConPermisos.Count} perfiles, " +
                    $"{modulosActivos.Count} módulos y " +
                    $"{_permisos.Count} permisos consultados.";
            }
            catch (Exception ex)
            {
                MensajeEstado =
                    "Error al consultar información del servidor.";

                MessageBox.Show(
                    ex.Message,
                    "Error de conexión",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );
            }
            finally
            {
                Cargando = false;
            }
        }

        // =====================================================
        // 9. EXPANDIR Y CONTRAER TODOS
        // =====================================================

        private void AlternarExpandirTodos()
        {
            if (RolesConPermisos.Count == 0)
                return;

            // Comprobamos si todos están expandidos.
            bool todosExpandidos =
                RolesConPermisos.All(r => r.EstaExpandido);

            // Si todos están abiertos, cerramos todos.
            // Si alguno está cerrado, abrimos todos.
            foreach (var rol in RolesConPermisos)
            {
                rol.EstaExpandido = !todosExpandidos;
            }
        }

        // =====================================================
        // 10. CREAR UN NUEVO PERFIL
        // =====================================================

        private async Task CrearNuevoRolAsync()
        {
            string nombre = NombreNuevoRol.Trim();

            string descripcion =
                DescripcionNuevoRol.Trim();

            // Validamos el nombre.
            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show(
                    "Debe ingresar el nombre del nuevo rol.");

                return;
            }

            // Evitamos nombres duplicados.
            bool existe = _perfiles.Any(p =>
                string.Equals(
                    p.Nombre,
                    nombre,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (existe)
            {
                MessageBox.Show(
                    "Ya existe un perfil con ese nombre.");

                return;
            }

            try
            {
                Cargando = true;

                MensajeEstado = "Creando nuevo perfil...";

                // Construimos la entidad existente.
                var nuevoPerfil = new Perfil(
                    0,
                    nombre,
                    true,
                    descripcion
                );

                // Utilizamos el DAO existente.
                // Endpoint: api/TblPerfiles/Crear
                await _perfilesDao.Crear(nuevoPerfil);

                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MensajeEstado = "Error al crear el perfil.";

                MessageBox.Show(
                    ex.Message,
                    "Error al crear perfil",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return;
            }
            finally
            {
                Cargando = false;
            }

            // Volvemos a consultar la API para obtener
            // el ID real del perfil recién creado.
            await CargarDatosAsync();

            // Expandimos el perfil recién creado.
            var rolCreado = RolesConPermisos.FirstOrDefault(r =>
                string.Equals(
                    r.Nombre,
                    nombre,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (rolCreado != null)
                rolCreado.EstaExpandido = true;
        }

        // =====================================================
        // 11. GUARDAR PERMISOS
        // =====================================================

        private async Task GuardarPermisosAsync()
        {
            if (RolesConPermisos.Count == 0)
            {
                MessageBox.Show(
                    "No existen perfiles para guardar.");

                return;
            }

            try
            {
                Cargando = true;

                int total = RolesConPermisos.Sum(
                    r => r.Modulos.Count);

                int procesados = 0;

                MensajeEstado = "Guardando permisos...";

                // Recorremos todos los perfiles.
                foreach (var rol in RolesConPermisos)
                {
                    // Recorremos los módulos del perfil.
                    foreach (var item in rol.Modulos)
                    {
                        // Construimos la entidad original.
                        var permiso = new Permiso(
                            item.PermisoId,
                            rol.PerfilId,
                            item.ModuloId,
                            item.PuedeVer,
                            item.PuedeCrear,
                            item.PuedeEditar,
                            item.PuedeEliminar
                        );

                        // Si el permiso no tiene ID,
                        // significa que todavía no existe.
                        if (item.PermisoId <= 0)
                        {
                            await _permisosDao.Crear(permiso);
                        }
                        else
                        {
                            await _permisosDao.Actualizar(permiso);
                        }

                        procesados++;

                        MensajeEstado =
                            $"Guardando permisos: {procesados}/{total}";
                    }
                }
            }
            catch (Exception ex)
            {
                MensajeEstado =
                    "Error al guardar los permisos.";

                MessageBox.Show(
                    ex.Message,
                    "Error al guardar permisos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return;
            }
            finally
            {
                Cargando = false;
            }

            // Recargamos para recuperar los IDs
            // de los permisos recién creados.
            await CargarDatosAsync();

            MessageBox.Show(
                "Los permisos fueron guardados correctamente.",
                "UEB SECURITY",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // =====================================================
        // 12. LIMPIAR FORMULARIO
        // =====================================================

        private void LimpiarFormulario()
        {
            NombreNuevoRol = "";
            DescripcionNuevoRol = "";

            MostrarFormularioNuevoRol = false;
        }
    }

    // =========================================================
    // 13. MODELO VISUAL DE CADA PERFIL
    // =========================================================
    // No es una entidad nueva del backend.
    // Sirve para representar los datos en la interfaz.

    public class PerfilRolItem : ViewModelBase
    {
        public int PerfilId { get; }

        public string Nombre { get; }

        public string Descripcion { get; }

        public bool Estado { get; }

        public string EstadoTexto =>
            Estado ? "Activo" : "Inactivo";

        // Módulos asociados al perfil.
        public ObservableCollection<ModuloPermisoItem> Modulos
        { get; } = new();

        private bool _estaExpandido;

        public bool EstaExpandido
        {
            get => _estaExpandido;
            set => SetProperty(
                ref _estaExpandido,
                value);
        }

        public PerfilRolItem(
            int perfilId,
            string nombre,
            string descripcion,
            bool estado)
        {
            PerfilId = perfilId;
            Nombre = nombre;
            Descripcion = descripcion;
            Estado = estado;
        }
    }

    // =========================================================
    // 14. MODELO VISUAL DE LOS PERMISOS DE CADA MÓDULO
    // =========================================================
    // Representa los cuatro permisos que se muestran
    // mediante los interruptores del XAML.

    public class ModuloPermisoItem : ViewModelBase
    {
        public int PermisoId { get; }

        public int PerfilId { get; }

        public int ModuloId { get; }

        public string NombreModulo { get; }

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

        public ModuloPermisoItem(
            int permisoId,
            int perfilId,
            int moduloId,
            string nombreModulo,
            bool puedeVer,
            bool puedeCrear,
            bool puedeEditar,
            bool puedeEliminar)
        {
            PermisoId = permisoId;
            PerfilId = perfilId;
            ModuloId = moduloId;
            NombreModulo = nombreModulo;

            _puedeVer = puedeVer;
            _puedeCrear = puedeCrear;
            _puedeEditar = puedeEditar;
            _puedeEliminar = puedeEliminar;
        }
    }
}
