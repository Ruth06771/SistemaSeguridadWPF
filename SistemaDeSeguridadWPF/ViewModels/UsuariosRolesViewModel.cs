
using CD.Repositories;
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
    public class UsuariosRolesViewModel : ViewModelBase
    {
        // =====================================================
        // 1. DEPENDENCIAS DE ACCESO A DATOS
        // =====================================================

        // Estos DAO permiten consultar información del backend.
        private readonly IUsuariosDao _usuariosDao;
        private readonly IPersonasDao _personasDao;
        private readonly IPerfilesDao _perfilesDao;

        // =====================================================
        // 2. CONFIGURACIÓN GENERAL
        // =====================================================

        // Cantidad de usuarios que se mostrarán por página.
        private const int TamanoPagina = 5;

        private int _paginaActual = 1;

        private bool _cargando;

        private string _textoBusqueda = "";

        private string _rolFiltroSeleccionado = "Todos";

        private string _estadoFiltroSeleccionado = "Todos";

        private UsuarioCuentaItem? _usuarioSeleccionado;

        private string _mensajeEstado =
            "Esperando conexión con el servidor.";

        // Aquí almacenamos todas las personas recibidas desde la API.
        private List<Persona> _personasRegistradas = new();
        // Conservamos los perfiles recibidos desde la API.
        // Necesitamos esta lista para obtener el ID real
        // del perfil seleccionado en el formulario.
        private List<Perfil> _perfilesRegistrados = new();

        // =====================================================
        // 3. COLECCIONES
        // =====================================================

        // Contiene todos los usuarios obtenidos del backend.
        public ObservableCollection<UsuarioCuentaItem> Usuarios
        { get; } = new();

        // Contiene únicamente los usuarios de la página actual.
        public ObservableCollection<UsuarioCuentaItem> UsuariosPaginados
        { get; } = new();

        // Roles que aparecerán en el filtro de la tabla.
        public ObservableCollection<string> ListaRolesFiltro
        { get; } = new();

        // Roles disponibles para asignar al registrar una cuenta.
        public ObservableCollection<string> RolesDisponiblesRegistro
        { get; } = new();

        // Estados disponibles para filtrar usuarios.
        public ObservableCollection<string> ListaEstadosFiltro
        { get; } = new()
            {
                "Todos",
                "Activo",
                "Inactivo"
            };

        // =====================================================
        // 4. PROPIEDADES DE ESTADO
        // =====================================================

        // Indica si actualmente se están consultando datos.
        public bool Cargando
        {
            get => _cargando;
            set => SetProperty(ref _cargando, value);
        }

        // Mensaje que informa el estado de conexión con la API.
        public string MensajeEstado
        {
            get => _mensajeEstado;
            set => SetProperty(ref _mensajeEstado, value);
        }

        // =====================================================
        // 5. BÚSQUEDA GENERAL DE USUARIOS
        // =====================================================

        public string TextoBusqueda
        {
            get => _textoBusqueda;

            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                {
                    // Cada vez que cambia el texto,
                    // volvemos a aplicar los filtros.
                    AplicarFiltros();
                }
            }
        }

        // =====================================================
        // 6. FILTRO POR ROL
        // =====================================================

        public string RolFiltroSeleccionado
        {
            get => _rolFiltroSeleccionado;

            set
            {
                if (SetProperty(ref _rolFiltroSeleccionado, value))
                {
                    AplicarFiltros();
                }
            }
        }

        // =====================================================
        // 7. FILTRO POR ESTADO
        // =====================================================

        public string EstadoFiltroSeleccionado
        {
            get => _estadoFiltroSeleccionado;

            set
            {
                if (SetProperty(ref _estadoFiltroSeleccionado, value))
                {
                    AplicarFiltros();
                }
            }
        }

        // =====================================================
        // 8. USUARIO SELECCIONADO
        // =====================================================

        public UsuarioCuentaItem? UsuarioSeleccionado
        {
            get => _usuarioSeleccionado;

            set
            {
                if (!SetProperty(ref _usuarioSeleccionado, value))
                    return;

                // Actualizamos los textos del formulario
                // dependiendo de si estamos registrando o editando.
                OnPropertyChanged(nameof(TituloFormularioUsuario));

                OnPropertyChanged(nameof(TextoBotonGuardarUsuario));
            }
        }

        // =====================================================
        // 9. PAGINACIÓN
        // =====================================================

        // Almacena los resultados después de aplicar filtros.
        private UsuarioCuentaItem[] _filtrados =
            Array.Empty<UsuarioCuentaItem>();

        // Cantidad total de usuarios que cumplen los filtros.
        public int TotalUsuarios => _filtrados.Length;

        // Calcula automáticamente el número total de páginas.
        public int TotalPaginas =>
            Math.Max(
                1,
                (int)Math.Ceiling(
                    (double)TotalUsuarios / TamanoPagina));

        // Indica el rango de usuarios que se está mostrando.
        public string RangoMostrado
        {
            get
            {
                if (TotalUsuarios == 0)
                    return "0-0";

                int inicio =
                    ((_paginaActual - 1) * TamanoPagina) + 1;

                int fin = Math.Min(
                    _paginaActual * TamanoPagina,
                    TotalUsuarios);

                return $"{inicio}-{fin}";
            }
        }

        // Texto de la página actual.
        public string PaginaActualTexto =>
            $"{_paginaActual} / {TotalPaginas}";

        // =====================================================
        // 10. PROPIEDADES DEL FORMULARIO
        // =====================================================

        private bool _mostrarFormularioRegistro;

        public bool MostrarFormularioRegistro
        {
            get => _mostrarFormularioRegistro;

            set => SetProperty(
                ref _mostrarFormularioRegistro,
                value);
        }

        // Cambia el título dependiendo de la operación.
        public string TituloFormularioUsuario =>
            UsuarioSeleccionado == null
                ? "Registrar Nuevo Usuario del Sistema"
                : "Editar Usuario del Sistema";

        // Cambia el texto del botón principal.
        public string TextoBotonGuardarUsuario =>
            UsuarioSeleccionado == null
                ? "Guardar Usuario"
                : "Actualizar Usuario";

        // =====================================================
        // 11. SELECTOR DE PERSONAS REGISTRADAS
        // =====================================================

        // Texto escrito en el buscador de personas.
        private string _busquedaPersonaRegistro = "";

        public string BusquedaPersonaRegistro
        {
            get => _busquedaPersonaRegistro;

            set
            {
                if (!SetProperty(
                    ref _busquedaPersonaRegistro,
                    value))
                    return;

                // Si el cambio viene de una selección,
                // no necesitamos ejecutar otra búsqueda.
                if (_actualizandoBusqueda)
                    return;

                // Al modificar manualmente el texto,
                // anulamos la selección anterior.
                PersonaSeleccionadaRegistro = null;

                // Buscamos coincidencias en TblPersonas.
                FiltrarPersonasDisponibles();
            }
        }

        // Colección que contiene las personas encontradas.
        public ObservableCollection<PersonaRegistroItem>
            PersonasDisponibles
        { get; } = new();

        // Persona que el usuario seleccionó en el buscador.
        private PersonaRegistroItem? _personaSeleccionadaRegistro;

        public PersonaRegistroItem? PersonaSeleccionadaRegistro
        {
            get => _personaSeleccionadaRegistro;

            set
            {
                if (!SetProperty(
                    ref _personaSeleccionadaRegistro,
                    value))
                    return;

                if (value != null)
                {
                    // Evitamos que al colocar el nombre
                    // en el buscador se vuelva a ejecutar el filtro.
                    _actualizandoBusqueda = true;

                    BusquedaPersonaRegistro =
                        value.NombreCompleto;

                    _actualizandoBusqueda = false;

                    // Cerramos la lista desplegable.
                    MostrarResultadosPersonas = false;
                }

                OnPropertyChanged(
                    nameof(DatosPersonaSeleccionada));
            }
        }

        // Controla la visibilidad del desplegable.
        private bool _mostrarResultadosPersonas;

        public bool MostrarResultadosPersonas
        {
            get => _mostrarResultadosPersonas;

            set => SetProperty(
                ref _mostrarResultadosPersonas,
                value);
        }

        // Bandera para evitar búsquedas innecesarias
        // cuando seleccionamos una persona.
        private bool _actualizandoBusqueda;

        // Información adicional debajo del buscador.
        public string DatosPersonaSeleccionada =>
            PersonaSeleccionadaRegistro == null
                ? "Seleccione una persona previamente registrada."
                : $"CI: {PersonaSeleccionadaRegistro.Carnet} | " +
                  PersonaSeleccionadaRegistro.TipoPersona;

        // =====================================================
        // 12. FILTRAR PERSONAS REGISTRADAS
        // =====================================================

        private void FiltrarPersonasDisponibles()
        {
            // Limpiamos los resultados anteriores.
            PersonasDisponibles.Clear();

            string busqueda =
                BusquedaPersonaRegistro.Trim();

            // Si el buscador está vacío,
            // no mostramos resultados.
            if (string.IsNullOrWhiteSpace(busqueda))
            {
                MostrarResultadosPersonas = false;
                return;
            }

            // Buscamos únicamente personas que:
            // 1. Estén registradas en TblPersonas.
            // 2. Estén activas.
            // 3. No tengan una cuenta en TblUsuarios.
            // 4. Coincidan con nombre, apellido o carnet.
            var resultados = _personasRegistradas
                .Where(p =>
                    p.Estado &&

                    !Usuarios.Any(
                        u => u.PersonaId == p.PersonaId) &&

                    (
                        p.Nombre.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)

                        ||

                        p.Apellidos.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)

                        ||

                        p.NumeroCarnet.Contains(
                            busqueda,
                            StringComparison.OrdinalIgnoreCase)
                    ))
                .Take(10)
                .ToList();

            // Convertimos las entidades Persona
            // en objetos preparados para mostrarse en el XAML.
            foreach (var persona in resultados)
            {
                PersonasDisponibles.Add(
                    new PersonaRegistroItem(persona));
            }

            // Abrimos el desplegable solamente
            // cuando encontramos coincidencias.
            MostrarResultadosPersonas =
                PersonasDisponibles.Count > 0;
        }

        // =====================================================
        // 13. CORREO INSTITUCIONAL
        // =====================================================

        private string _correoInstitucional = "";

        public string CorreoInstitucional
        {
            get => _correoInstitucional;

            set => SetProperty(
                ref _correoInstitucional,
                value);
        }

        // =====================================================
        // 14. CONTRASEÑA
        // =====================================================

        private string _passwordUsuario = "";

        public string PasswordUsuario
        {
            get => _passwordUsuario;

            set => SetProperty(
                ref _passwordUsuario,
                value);
        }

        // =====================================================
        // 15. ROL PARA EL REGISTRO
        // =====================================================

        private string _rolSeleccionadoRegistro = "";

        public string RolSeleccionadoRegistro
        {
            get => _rolSeleccionadoRegistro;

            set => SetProperty(
                ref _rolSeleccionadoRegistro,
                value);
        }

        // =====================================================
        // 16. ESTADO DEL NUEVO USUARIO
        // =====================================================

        private bool _nuevoUsuarioActivo = true;

        public bool NuevoUsuarioActivo
        {
            get => _nuevoUsuarioActivo;

            set => SetProperty(
                ref _nuevoUsuarioActivo,
                value);
        }

        // =====================================================
        // 17. COMANDOS
        // =====================================================

        public RelayCommand ToggleFormularioRegistroCommand { get; }

        public RelayCommand CancelarRegistroCommand { get; }

        public RelayCommand GuardarUsuarioCommand { get; }

        public RelayCommand EditarUsuarioCommand { get; }

        public RelayCommand CambiarEstadoUsuarioCommand { get; }

        public RelayCommand ResetearPasswordCommand { get; }

        public RelayCommand EliminarUsuarioCommand { get; }

        public RelayCommand AlternarVisibilidadPasswordCommand { get; }

        public RelayCommand PaginaAnteriorCommand { get; }

        public RelayCommand PaginaSiguienteCommand { get; }

        public RelayCommand IrPaginaCommand { get; }

        // =====================================================
        // 18. CONSTRUCTOR
        // =====================================================

        public UsuariosRolesViewModel(
            IUsuariosDao usuariosDao,
            IPersonasDao personasDao,
            IPerfilesDao perfilesDao)
        {
            // Recibimos las dependencias desde el contenedor
            // o desde la configuración de la aplicación.
            _usuariosDao = usuariosDao;
            _personasDao = personasDao;
            _perfilesDao = perfilesDao;

            // ---------------------------------------------
            // ABRIR Y CERRAR FORMULARIO
            // ---------------------------------------------

            ToggleFormularioRegistroCommand =
                new RelayCommand(_ =>
                {
                    MostrarFormularioRegistro =
                        !MostrarFormularioRegistro;

                    if (MostrarFormularioRegistro)
                    {
                        UsuarioSeleccionado = null;
                        LimpiarFormulario();
                        MostrarFormularioRegistro = true;
                    }
                });

            // ---------------------------------------------
            // CANCELAR REGISTRO
            // ---------------------------------------------

            CancelarRegistroCommand =
                new RelayCommand(_ =>
                    LimpiarFormulario());

            // ---------------------------------------------
            // GUARDAR USUARIO
            // ---------------------------------------------

            // Ejecuta el registro de usuario de forma asíncrona.
            // La interfaz seguirá respondiendo mientras se comunica con la API.
            GuardarUsuarioCommand =
                new RelayCommand(async _ =>
                    await RegistrarUsuarioAsync(),
                    _ => !Cargando);

            // ---------------------------------------------
            // EDITAR USUARIO
            // ---------------------------------------------

            EditarUsuarioCommand =
                new RelayCommand(p =>
                {
                    if (p is UsuarioCuentaItem usuario)
                    {
                        UsuarioSeleccionado = usuario;

                        MostrarFormularioRegistro = true;

                        // Buscamos la persona vinculada
                        // a esta cuenta en TblPersonas.
                        var persona = _personasRegistradas
                            .FirstOrDefault(
                                x => x.PersonaId == usuario.PersonaId);

                        if (persona != null)
                        {
                            // En edición sí permitimos seleccionar
                            // a la persona que ya tiene esta cuenta.
                            PersonaSeleccionadaRegistro =
                                new PersonaRegistroItem(persona);
                        }
                        else
                        {
                            PersonaSeleccionadaRegistro = null;

                            BusquedaPersonaRegistro =
                                usuario.NombreCompleto;
                        }

                        CorreoInstitucional =
                            usuario.EmailLogin;

                        RolSeleccionadoRegistro =
                            usuario.RolAsignado;

                        NuevoUsuarioActivo =
                            usuario.EsActivo;

                        OnPropertyChanged(
                            nameof(TituloFormularioUsuario));

                        OnPropertyChanged(
                            nameof(TextoBotonGuardarUsuario));
                    }
                });

            // ---------------------------------------------
            // CAMBIAR ESTADO
            // ---------------------------------------------

            CambiarEstadoUsuarioCommand =
                new RelayCommand(_ =>
                    InformarPendiente());

            // ---------------------------------------------
            // RESETEAR CONTRASEÑA
            // ---------------------------------------------

            ResetearPasswordCommand =
                new RelayCommand(_ =>
                    InformarPendiente());

            // ---------------------------------------------
            // ELIMINAR USUARIO
            // ---------------------------------------------

            EliminarUsuarioCommand =
                new RelayCommand(_ =>
                    InformarPendiente());

            // ---------------------------------------------
            // VISIBILIDAD DE CONTRASEÑA
            // ---------------------------------------------

            AlternarVisibilidadPasswordCommand =
                new RelayCommand(_ => { });

            // =================================================
            // COMANDOS DE PAGINACIÓN
            // =================================================

            // Página anterior.
            PaginaAnteriorCommand =
                new RelayCommand(_ =>
                {
                    if (_paginaActual > 1)
                    {
                        _paginaActual--;
                        ActualizarPagina();
                    }
                });

            // Página siguiente.
            PaginaSiguienteCommand =
                new RelayCommand(_ =>
                {
                    if (_paginaActual < TotalPaginas)
                    {
                        _paginaActual++;
                        ActualizarPagina();
                    }
                });

            // Ir directamente a una página.
            IrPaginaCommand =
                new RelayCommand(p =>
                {
                    if (int.TryParse(
                        p?.ToString(),
                        out int pagina) &&

                        pagina >= 1 &&
                        pagina <= TotalPaginas)
                    {
                        _paginaActual = pagina;
                        ActualizarPagina();
                    }
                });

            // Iniciamos la carga de información del backend.
            _ = CargarDatosAsync();
        }

        // =====================================================
        // 19. CARGAR DATOS DESDE EL BACKEND
        // =====================================================

        public async Task CargarDatosAsync()
        {
            // Evitamos ejecutar dos cargas simultáneas.
            if (Cargando)
                return;

            Cargando = true;

            MensajeEstado =
                "Consultando usuarios, personas y perfiles...";

            try
            {
                // Consultamos las tres tablas en paralelo.
                var usuariosTask =
                    _usuariosDao.ObtenerTodos();

                var personasTask =
                    _personasDao.ObtenerTodos();

                var perfilesTask =
                    _perfilesDao.ObtenerTodos();

                // Esperamos que las tres consultas terminen.
                await Task.WhenAll(
                    usuariosTask,
                    personasTask,
                    perfilesTask);

                // Recuperamos los resultados.
                var usuarios = await usuariosTask;

                var personas = await personasTask;

                var perfiles = await perfilesTask;

                // Guardamos las personas y perfiles originales.
                // Así podemos recuperar sus identificadores reales
                // cuando se registre una cuenta.
                _perfilesRegistrados = perfiles.ToList();

                // Guardamos todas las personas recibidas.
                // Esta lista será utilizada por el buscador.
                _personasRegistradas = personas.ToList();

                // Creamos diccionarios para relacionar
                // usuarios con personas y perfiles.
                var personasPorId = personas.ToDictionary(
                    p => p.PersonaId);

                var perfilesPorId = perfiles.ToDictionary(
                    p => p.PerfilId);

                // Limpiamos la tabla anterior.
                Usuarios.Clear();

                // Construimos la lista visual de usuarios.
                foreach (var usuario in usuarios)
                {
                    // Buscamos la persona relacionada.
                    personasPorId.TryGetValue(
                        usuario.PersonaId,
                        out var persona);

                    // Buscamos el perfil relacionado.
                    perfilesPorId.TryGetValue(
                        usuario.PerfilId,
                        out var perfil);

                    // Creamos el elemento que aparecerá
                    // en la tabla de cuentas de usuario.
                    Usuarios.Add(new UsuarioCuentaItem
                    {
                        UsuarioId = usuario.UsuarioId,

                        PersonaId = usuario.PersonaId,

                        PerfilId = usuario.PerfilId,

                        NombreCompleto = persona == null
                            ? "Persona no encontrada"
                            : $"{persona.Nombre} {persona.Apellidos}",

                        CedulaIdentidad =
                            persona?.NumeroCarnet ?? "---",

                        EmailLogin = usuario.Correo,

                        RolAsignado =
                            perfil?.Nombre ?? "Sin perfil",

                        EsActivo = usuario.Estado
                    });
                }

                // Actualizamos los filtros de roles.
                ListaRolesFiltro.Clear();

                RolesDisponiblesRegistro.Clear();

                ListaRolesFiltro.Add("Todos");

                // Solo mostramos perfiles activos.
                foreach (var perfil in perfiles.Where(
                    p => p.Estado))
                {
                    ListaRolesFiltro.Add(perfil.Nombre);

                    RolesDisponiblesRegistro.Add(
                        perfil.Nombre);
                }

                // Seleccionamos el primer rol disponible.
                RolSeleccionadoRegistro =
                    RolesDisponiblesRegistro.FirstOrDefault() ?? "";

                // Aplicamos filtros y paginación.
                AplicarFiltros();

                // Actualizamos el buscador de personas
                // si ya existe un texto de búsqueda.
                FiltrarPersonasDisponibles();

                MensajeEstado =
                    $"Conexión correcta. {Usuarios.Count} " +
                    "usuarios obtenidos desde la API.";
            }
            catch (Exception ex)
            {
                MensajeEstado =
                    "Error al consultar el servidor.";

                MessageBox.Show(
                    ex.Message,
                    "Error de conexión con UEB SECURITY",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                // Finalizamos el indicador de carga.
                Cargando = false;
            }
        }

        // =====================================================
        // 20. APLICAR FILTROS A LOS USUARIOS
        // =====================================================

        private void AplicarFiltros()
        {
            string busqueda = TextoBusqueda.Trim();

            // Filtramos por nombre, CI, correo,
            // rol y estado de la cuenta.
            _filtrados = Usuarios.Where(usuario =>
            {
                // Coincidencia con el texto de búsqueda.
                bool coincideBusqueda =
                    string.IsNullOrWhiteSpace(busqueda) ||

                    usuario.NombreCompleto.Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase) ||

                    usuario.CedulaIdentidad.Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase) ||

                    usuario.EmailLogin.Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase);

                // Coincidencia con el rol seleccionado.
                bool coincideRol =
                    RolFiltroSeleccionado == "Todos" ||

                    usuario.RolAsignado ==
                    RolFiltroSeleccionado;

                // Coincidencia con el estado seleccionado.
                bool coincideEstado =
                    EstadoFiltroSeleccionado == "Todos" ||

                    (
                        EstadoFiltroSeleccionado == "Activo" &&
                        usuario.EsActivo
                    ) ||

                    (
                        EstadoFiltroSeleccionado == "Inactivo" &&
                        !usuario.EsActivo
                    );

                return coincideBusqueda &&
                       coincideRol &&
                       coincideEstado;

            }).ToArray();

            // Cuando cambia un filtro,
            // regresamos a la primera página.
            _paginaActual = 1;

            OnPropertyChanged(nameof(TotalUsuarios));

            OnPropertyChanged(nameof(TotalPaginas));

            ActualizarPagina();
        }

        // =====================================================
        // 21. ACTUALIZAR LA PÁGINA ACTUAL
        // =====================================================

        private void ActualizarPagina()
        {
            // Limpiamos los elementos anteriores.
            UsuariosPaginados.Clear();

            // Obtenemos solamente los usuarios
            // correspondientes a la página actual.
            foreach (var usuario in _filtrados
                .Skip((_paginaActual - 1) * TamanoPagina)
                .Take(TamanoPagina))
            {
                UsuariosPaginados.Add(usuario);
            }

            // Actualizamos los textos de paginación.
            OnPropertyChanged(nameof(RangoMostrado));

            OnPropertyChanged(nameof(PaginaActualTexto));

            OnPropertyChanged(nameof(TotalUsuarios));

            OnPropertyChanged(nameof(TotalPaginas));
        }


        // =====================================================
        // REGISTRAR UNA NUEVA CUENTA DE USUARIO
        // =====================================================

        private async Task RegistrarUsuarioAsync()
        {
            // -------------------------------------------------
            // 1. VALIDAR PERSONA SELECCIONADA
            // -------------------------------------------------

            if (PersonaSeleccionadaRegistro == null)
            {
                MessageBox.Show(
                    "Debe seleccionar una persona registrada en el sistema.",
                    "Persona requerida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 2. VALIDAR CORREO ELECTRÓNICO
            // -------------------------------------------------

            string correo = CorreoInstitucional.Trim();

            if (string.IsNullOrWhiteSpace(correo) ||
                !correo.Contains("@") ||
                correo.EndsWith("@") ||
                correo.Contains(" "))
            {
                MessageBox.Show(
                    "Ingrese un correo electrónico válido.",
                    "Correo incorrecto",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 3. VALIDAR CONTRASEÑA
            // -------------------------------------------------

            if (string.IsNullOrWhiteSpace(PasswordUsuario))
            {
                MessageBox.Show(
                    "Debe ingresar una contraseña.",
                    "Contraseña requerida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 4. RECUPERAR PERFIL SELECCIONADO
            // -------------------------------------------------

            var perfilSeleccionado = _perfilesRegistrados
                .FirstOrDefault(p =>
                    p.Nombre == RolSeleccionadoRegistro &&
                    p.Estado);

            if (perfilSeleccionado == null)
            {
                MessageBox.Show(
                    "Seleccione un perfil válido y activo.",
                    "Perfil requerido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 5. RECUPERAR PERSONA SELECCIONADA
            // -------------------------------------------------

            int personaId = PersonaSeleccionadaRegistro.PersonaId;

            var persona = _personasRegistradas
                .FirstOrDefault(p =>
                    p.PersonaId == personaId &&
                    p.Estado);

            if (persona == null)
            {
                MessageBox.Show(
                    "La persona seleccionada no existe o está inactiva.",
                    "Persona no válida",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 6. EVITAR CUENTAS DUPLICADAS
            // -------------------------------------------------

            bool yaTieneCuenta = Usuarios.Any(u =>
                u.PersonaId == personaId);

            if (yaTieneCuenta)
            {
                MessageBox.Show(
                    "Esta persona ya tiene una cuenta de usuario registrada.",
                    "Cuenta duplicada",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 7. EVITAR CORREOS DUPLICADOS
            // -------------------------------------------------

            bool correoExiste = Usuarios.Any(u =>
                string.Equals(
                    u.EmailLogin.Trim(),
                    correo,
                    StringComparison.OrdinalIgnoreCase));

            if (correoExiste)
            {
                MessageBox.Show(
                    "Este correo ya está asociado a otra cuenta.",
                    "Correo duplicado",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // -------------------------------------------------
            // 8. CONSTRUIR ENTIDAD USUARIO
            // -------------------------------------------------

            Usuarios nuevoUsuario;

            try
            {
                nuevoUsuario = new Usuarios(
                    usuarioId: 0,
                    personaId: personaId,
                    perfilId: perfilSeleccionado.PerfilId,
                    correo: correo,
                    password: PasswordUsuario,
                    estado: NuevoUsuarioActivo
                );
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Datos incorrectos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Esta variable indica si el registro terminó correctamente.
            bool registroExitoso = false;

            // -------------------------------------------------
            // 9. ENVIAR REGISTRO AL BACKEND
            // -------------------------------------------------

            try
            {
                Cargando = true;

                MensajeEstado = "Registrando cuenta de usuario...";

                // Enviamos el usuario mediante el DAO.
                int resultado = await _usuariosDao.Crear(nuevoUsuario);

                if (resultado <= 0)
                {
                    throw new Exception(
                        "La API no confirmó la creación del usuario.");
                }

                // -------------------------------------------------
                // 10. CONFIRMAR REGISTRO
                // -------------------------------------------------

                MessageBox.Show(
                    "La cuenta de usuario se registró correctamente.",
                    "Registro exitoso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                // Limpiamos el formulario.
                LimpiarFormulario();

                // Indicamos que el registro fue exitoso.
                registroExitoso = true;
            }
            catch (Exception ex)
            {
                MensajeEstado = "No se pudo registrar el usuario.";

                MessageBox.Show(
                    "Ocurrió un problema al registrar la cuenta.\n\n" +
                    ex.Message,
                    "Error de registro",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                // Liberamos el indicador de carga.
                Cargando = false;
            }

            // -------------------------------------------------
            // 11. ACTUALIZAR DATOS DESDE LA API
            // -------------------------------------------------

            // IMPORTANTE:
            // Esta consulta se ejecuta después del finally.
            // Así Cargando ya está en false y la consulta
            // puede ejecutarse correctamente.

            if (registroExitoso)
            {
                MensajeEstado = "Actualizando información...";

                await CargarDatosAsync();
            }
        }

        // =====================================================
        // 22. LIMPIAR FORMULARIO
        // =====================================================

        private void LimpiarFormulario()
        {
            // Quitamos el usuario seleccionado.
            UsuarioSeleccionado = null;

            // Limpiamos la persona seleccionada.
            PersonaSeleccionadaRegistro = null;

            // Limpiamos el texto de búsqueda.
            BusquedaPersonaRegistro = "";

            // Limpiamos los resultados del buscador.
            PersonasDisponibles.Clear();

            MostrarResultadosPersonas = false;

            // Limpiamos los demás campos.
            CorreoInstitucional = "";

            PasswordUsuario = "";

            NuevoUsuarioActivo = true;

            // Seleccionamos el primer rol disponible.
            RolSeleccionadoRegistro =
                RolesDisponiblesRegistro.FirstOrDefault() ?? "";

            // Cerramos el formulario.
            MostrarFormularioRegistro = false;

            // Actualizamos los textos.
            OnPropertyChanged(nameof(TituloFormularioUsuario));

            OnPropertyChanged(nameof(TextoBotonGuardarUsuario));

            OnPropertyChanged(nameof(DatosPersonaSeleccionada));
        }

        // =====================================================
        // 23. OPERACIONES PENDIENTES DEL BACKEND
        // =====================================================

        private static void InformarPendiente()
        {
            MessageBox.Show(
                "Esta operación se habilitará después de " +
                "implementar el almacenamiento seguro de " +
                "contraseñas y validar los contratos de " +
                "escritura del backend.",

                "Operación pendiente",

                MessageBoxButton.OK,

                MessageBoxImage.Information);
        }
    }

    // =========================================================
    // 24. MODELO VISUAL DE LA PERSONA SELECCIONABLE
    // =========================================================

    // Esta clase NO representa una nueva tabla.
    // Es únicamente un objeto que facilita mostrar
    // la información de Persona en el buscador XAML.

    public class PersonaRegistroItem
    {
        // Conservamos la entidad original.
        public Persona Entidad { get; }

        // Identificador de la persona en TblPersonas.
        public int PersonaId => Entidad.PersonaId;

        // Nombre y apellidos completos.
        public string NombreCompleto =>
            $"{Entidad.Nombre} {Entidad.Apellidos}".Trim();

        // Número de carnet de identidad.
        public string Carnet =>
            Entidad.NumeroCarnet;

        // Tipo de persona: estudiante, docente, etc.
        public string TipoPersona =>
            Entidad.TipoPersona;

        // Constructor: recibe una persona existente.
        public PersonaRegistroItem(Persona persona)
        {
            Entidad = persona;
        }
    }

    // =========================================================
    // 25. MODELO VISUAL DE LA TABLA DE USUARIOS
    // =========================================================

    public class UsuarioCuentaItem
    {
        public int UsuarioId { get; set; }

        public int PersonaId { get; set; }

        public int PerfilId { get; set; }

        // Formato visual del identificador.
        public string IdUsuarioFormateado =>
            $"USR-{UsuarioId:D4}";

        public string NombreCompleto { get; set; } = "";

        public string CedulaIdentidad { get; set; } = "";

        public string EmailLogin { get; set; } = "";

        public string RolAsignado { get; set; } = "";

        public bool EsActivo { get; set; }

        // Por ahora no tenemos el registro de último acceso.
        public string UltimoAccesoTexto =>
            "Sin registro disponible";

        // Generamos las iniciales para el avatar.
        public string Iniciales
        {
            get
            {
                var partes = NombreCompleto.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

                return string.Concat(
                    partes.Take(2).Select(p => p[0]))
                    .ToUpper();
            }
        }

        // Colores utilizados en el avatar de la tabla.
        public string AvatarBackground => "#133844";

        public string AvatarBorder => "#1E5B6E";

        public string AvatarForeground => "#00DCE5";
    }
}
