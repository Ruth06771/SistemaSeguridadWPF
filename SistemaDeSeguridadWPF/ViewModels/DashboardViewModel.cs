using CD.Repositories;
using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        private readonly IPersonasDao _personasDao;
        private readonly IGrupoDao _grupoDao;
        private readonly IGrupoDetalleDao _grupoDetalleDao;
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IAreaDao _areaDao;
        private readonly ILectoresDao _lectoresDao;
        private readonly IPasesEspecialesDao _pasesEspecialesDao;

        private List<GrupoResumenDashboardItem> _todosLosGruposResumen = new();
        private List<PersonaResumenDashboardItem> _todasLasPersonasResumen = new();

        // =========================================================
        // CABECERA EN VIVO
        // =========================================================
        private string _fechaActualTexto = DateTime.Now.ToString("dddd, dd 'de' MMMM yyyy");
        public string FechaActualTexto
        {
            get => _fechaActualTexto;
            set => SetProperty(ref _fechaActualTexto, value);
        }

        private string _ultimaActualizacionTexto = "Sincronizado";
        public string UltimaActualizacionTexto
        {
            get => _ultimaActualizacionTexto;
            set => SetProperty(ref _ultimaActualizacionTexto, value);
        }

        private string _subtituloSistemaTexto = "Resumen general de personas, grupos y control de accesos";
        public string SubtituloSistemaTexto
        {
            get => _subtituloSistemaTexto;
            set => SetProperty(ref _subtituloSistemaTexto, value);
        }

        // =========================================================
        // 4 TARJETAS KPI (RESUMEN GENERAL DE LA BD)
        // =========================================================
        private string _totalPersonasKpi = "0";
        public string TotalPersonasKpi
        {
            get => _totalPersonasKpi;
            set => SetProperty(ref _totalPersonasKpi, value);
        }

        private string _desglosePersonasSubtitulo = "0 docentes · 0 estudiantes";
        public string DesglosePersonasSubtitulo
        {
            get => _desglosePersonasSubtitulo;
            set => SetProperty(ref _desglosePersonasSubtitulo, value);
        }

        private string _totalGruposKpi = "0";
        public string TotalGruposKpi
        {
            get => _totalGruposKpi;
            set => SetProperty(ref _totalGruposKpi, value);
        }

        private string _desgloseGruposSubtitulo = "0 académicos · 0 externos";
        public string DesgloseGruposSubtitulo
        {
            get => _desgloseGruposSubtitulo;
            set => SetProperty(ref _desgloseGruposSubtitulo, value);
        }

        private string _totalAccesosHistoricosKpi = "0";
        public string TotalAccesosHistoricosKpi
        {
            get => _totalAccesosHistoricosKpi;
            set => SetProperty(ref _totalAccesosHistoricosKpi, value);
        }

        private string _desgloseAccesosSubtitulo = "0 permitidos · 0 denegados";
        public string DesgloseAccesosSubtitulo
        {
            get => _desgloseAccesosSubtitulo;
            set => SetProperty(ref _desgloseAccesosSubtitulo, value);
        }

        private string _infraestructuraKpi = "0 / 0";
        public string InfraestructuraKpi
        {
            get => _infraestructuraKpi;
            set => SetProperty(ref _infraestructuraKpi, value);
        }

        private string _desgloseInfraestructuraSubtitulo = "Aulas y lectores activos";
        public string DesgloseInfraestructuraSubtitulo
        {
            get => _desgloseInfraestructuraSubtitulo;
            set => SetProperty(ref _desgloseInfraestructuraSubtitulo, value);
        }

        // =========================================================
        // FILTROS DE TABLAS
        // =========================================================
        private string _filtroTipoGrupo = "Todos";
        public string FiltroTipoGrupo
        {
            get => _filtroTipoGrupo;
            set
            {
                if (SetProperty(ref _filtroTipoGrupo, value))
                    AplicarFiltroGrupos();
            }
        }

        private string _filtroTipoPersona = "Todos";
        public string FiltroTipoPersona
        {
            get => _filtroTipoPersona;
            set
            {
                if (SetProperty(ref _filtroTipoPersona, value))
                    AplicarFiltroPersonas();
            }
        }

        // =========================================================
        // COLECCIONES
        // =========================================================
        public ObservableCollection<GrupoResumenDashboardItem> GruposResumen { get; } = new();
        public ObservableCollection<PersonaResumenDashboardItem> PersonasResumen { get; } = new();
        public ObservableCollection<AlertaDashboardItem> AlertasRecientes { get; } = new();

        public ICommand RefrescarCommand { get; }
        public ICommand FiltrarGruposCommand { get; }
        public ICommand FiltrarPersonasCommand { get; }

        public DashboardViewModel()
            : this(
                new PersonasApiDao(),
                new GrupoApiDao(),
                new GrupoDetalleApiDao(),
                new RegistroAccesosApiDao(),
                new AreaApiDao(),
                new LectoresApiDao(),
                new PasesEspecialesApiDao())
        {
        }

        public DashboardViewModel(
            IPersonasDao personasDao,
            IGrupoDao grupoDao,
            IGrupoDetalleDao grupoDetalleDao,
            IRegistroAccesoDao registroAccesoDao,
            IAreaDao areaDao,
            ILectoresDao lectoresDao,
            IPasesEspecialesDao pasesEspecialesDao)
        {
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _grupoDao = grupoDao ?? throw new ArgumentNullException(nameof(grupoDao));
            _grupoDetalleDao = grupoDetalleDao ?? throw new ArgumentNullException(nameof(grupoDetalleDao));
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _pasesEspecialesDao = pasesEspecialesDao ?? throw new ArgumentNullException(nameof(pasesEspecialesDao));

            RefrescarCommand = new AsyncRelayCommand(_ => CargarDatosAsync());
            FiltrarGruposCommand = new RelayCommand(param =>
            {
                if (param is string filtro)
                    FiltroTipoGrupo = filtro;
            });
            FiltrarPersonasCommand = new RelayCommand(param =>
            {
                if (param is string filtro)
                    FiltroTipoPersona = filtro;
            });
        }

        public async Task CargarDatosAsync()
        {
            try
            {
                UltimaActualizacionTexto = "Sincronizando con PostgreSQL...";

                var personasTask = _personasDao.ObtenerTodos();
                var gruposTask = _grupoDao.ObtenerTodos();
                var detallesTask = _grupoDetalleDao.ObtenerTodos();
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();
                var pasesTask = _pasesEspecialesDao.ObtenerTodos();
                var academicosTask = CargarCatalogoReflexionAsync("AcademicoApiDao");
                var externosTask = CargarCatalogoReflexionAsync("ExternoApiDao");
                var materiasTask = CargarCatalogoReflexionAsync("MateriaApiDao", "MateriasApiDao");

                await Task.WhenAll(
                    personasTask,
                    gruposTask,
                    detallesTask,
                    registrosTask,
                    areasTask,
                    lectoresTask,
                    pasesTask,
                    academicosTask,
                    externosTask,
                    materiasTask);

                var personas = personasTask.Result ?? new List<Persona>();
                var grupos = gruposTask.Result ?? new List<Grupo>();
                var detalles = detallesTask.Result ?? new List<GrupoDetalle>();
                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var areas = areasTask.Result ?? new List<Area>();
                var lectores = lectoresTask.Result ?? new List<Lector>();
                var pases = pasesTask.Result ?? new List<PasesEspeciales>();

                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);
                var mapaLectores = lectores.ToDictionary(l => l.LectorId, l => l);
                var mapaAreas = areas.ToDictionary(a => a.AreaId, a => a);
                var mapaMaterias = ConstruirMapaNombres(materiasTask.Result, "MateriaId", "Nombre", "sMateria_nombre");

                // Mapa de materia/actividad vinculada por GrupoId desde Academico y Externo
                var actividadPorGrupo = new Dictionary<int, string>();
                foreach (var aca in academicosTask.Result)
                {
                    int gId = LeerIntPropiedad(aca, "GrupoId", "lGrupo_id");
                    int mId = LeerIntPropiedad(aca, "MateriaId", "lMateria_id");
                    string nomGrupo = LeerStringPropiedad(aca, "NombreGrupo", "sAcademico_nombre_grupo");

                    if (gId > 0)
                    {
                        string matNombre = (mId > 0 && mapaMaterias.TryGetValue(mId, out var mn)) ? mn : string.Empty;
                        actividadPorGrupo[gId] = !string.IsNullOrWhiteSpace(matNombre)
                            ? (string.IsNullOrWhiteSpace(nomGrupo) ? matNombre : $"{matNombre} ({nomGrupo})")
                            : (string.IsNullOrWhiteSpace(nomGrupo) ? "Asignación Académica" : nomGrupo);
                    }
                }

                foreach (var ext in externosTask.Result)
                {
                    int gId = LeerIntPropiedad(ext, "GrupoId", "lGrupo_id");
                    string nomExt = LeerStringPropiedad(ext, "NombreExterno", "Nombre", "sExterno_nm");
                    if (gId > 0 && !string.IsNullOrWhiteSpace(nomExt))
                        actividadPorGrupo[gId] = nomExt;
                }

                DateTime ahora = DateTime.Now;
                FechaActualTexto = ahora.ToString("dddd, dd 'de' MMMM yyyy");

                // ---------------------------------------------------------
                // 1. KPIs DE PERSONAS, GRUPOS, ACCESOS E INFRAESTRUCTURA
                // ---------------------------------------------------------
                int docentesCount = personas.Count(p =>
                    !string.IsNullOrWhiteSpace(p.TipoPersona) &&
                    p.TipoPersona.Contains("DOCENTE", StringComparison.OrdinalIgnoreCase));

                int estudiantesCount = personas.Count(p =>
                    !string.IsNullOrWhiteSpace(p.TipoPersona) &&
                    p.TipoPersona.Contains("ESTUDIANTE", StringComparison.OrdinalIgnoreCase));

                TotalPersonasKpi = personas.Count.ToString();
                DesglosePersonasSubtitulo = $"{docentesCount} docentes · {estudiantesCount} estudiantes";

                int gruposAcademicos = grupos.Count(g =>
                    !string.IsNullOrWhiteSpace(g.TipoGrupo) &&
                    g.TipoGrupo.Contains("ACAD", StringComparison.OrdinalIgnoreCase));
                int gruposExternos = grupos.Count(g =>
                    !string.IsNullOrWhiteSpace(g.TipoGrupo) &&
                    g.TipoGrupo.Contains("EXTERN", StringComparison.OrdinalIgnoreCase));

                TotalGruposKpi = grupos.Count.ToString();
                DesgloseGruposSubtitulo = $"{gruposAcademicos} académicos · {gruposExternos} externos";

                int permitidosTotal = registros.Count(r => r.Autorizado);
                int denegadosTotal = registros.Count(r => !r.Autorizado);
                TotalAccesosHistoricosKpi = registros.Count.ToString();
                DesgloseAccesosSubtitulo = $"{permitidosTotal} permitidos · {denegadosTotal} denegados";

                int pasesActivos = pases.Count(p => p.Estado);
                InfraestructuraKpi = $"{areas.Count} / {lectores.Count}";
                DesgloseInfraestructuraSubtitulo = $"{areas.Count} aulas · {lectores.Count} lectores · {pasesActivos} pases";

                SubtituloSistemaTexto = $"{personas.Count} personas en padrón · {grupos.Count} grupos creados · {registros.Count} marcaciones históricas";

                // ---------------------------------------------------------
                // 2. TABLA 1: RESUMEN DE GRUPOS Y DOCENTE RESPONSABLE
                // ---------------------------------------------------------
                var listaGrupos = new List<GrupoResumenDashboardItem>();

                foreach (var g in grupos.OrderByDescending(x => x.GrupoId))
                {
                    var integrantes = detalles.Where(d => d.GrupoId == g.GrupoId).ToList();

                    // Detectar docente responsable (por rol en GrupoDetalle o por TipoPersona == Docente)
                    string docenteLider = "Sin docente asignado";
                    foreach (var det in integrantes)
                    {
                        if (!mapaPersonas.TryGetValue(det.PersonaId, out var per)) continue;

                        bool esDocente =
                            (!string.IsNullOrWhiteSpace(det.Tipo) && det.Tipo.Contains("DOCENTE", StringComparison.OrdinalIgnoreCase)) ||
                            (!string.IsNullOrWhiteSpace(per.TipoPersona) && per.TipoPersona.Contains("DOCENTE", StringComparison.OrdinalIgnoreCase));

                        if (esDocente)
                        {
                            docenteLider = $"{per.Nombre} {per.Apellidos}".Trim();
                            break;
                        }
                    }

                    bool esExterno = !string.IsNullOrWhiteSpace(g.TipoGrupo) &&
                                     g.TipoGrupo.Contains("EXTERN", StringComparison.OrdinalIgnoreCase);

                    string actividad = actividadPorGrupo.TryGetValue(g.GrupoId, out var act)
                        ? act
                        : (esExterno ? "Actividad Externa" : "Sin materia vinculada");

                    listaGrupos.Add(new GrupoResumenDashboardItem
                    {
                        GrupoId = g.GrupoId,
                        NombreGrupo = $"#{g.GrupoId} · {g.Descripcion}",
                        TipoGrupo = string.IsNullOrWhiteSpace(g.TipoGrupo) ? "Académico" : g.TipoGrupo,
                        CategoriaFiltro = esExterno ? "Externos" : "Académicos",
                        BadgeBg = esExterno ? "#3D2B14" : "#14354B",
                        BadgeBorder = esExterno ? "#8C5B1E" : "#286C96",
                        BadgeFg = esExterno ? "#FFC15E" : "#5CC8FF",
                        MateriaActividad = actividad,
                        DocenteResponsable = docenteLider,
                        CantidadIntegrantes = $"{integrantes.Count} pers.",
                        EstaActivo = g.Estado
                    });
                }

                _todosLosGruposResumen = listaGrupos;
                AplicarFiltroGrupos();

                // ---------------------------------------------------------
                // 3. TABLA 2: RESUMEN DEL PADRÓN DE PERSONAS Y ÚLTIMO ACCESO
                // ---------------------------------------------------------
                var gruposPorPersona = detalles
                    .GroupBy(d => d.PersonaId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var ultimoAccesoPorPersona = registros
                    .Where(r => r.PersonaId > 0)
                    .GroupBy(r => r.PersonaId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(x => x.FechaHora).First());

                var listaPersonas = new List<PersonaResumenDashboardItem>();

                foreach (var per in personas.OrderByDescending(p => p.PersonaId))
                {
                    string tipo = string.IsNullOrWhiteSpace(per.TipoPersona) ? "Sin rol" : per.TipoPersona;
                    bool esDoc = tipo.Contains("DOCENTE", StringComparison.OrdinalIgnoreCase);
                    bool esEst = tipo.Contains("ESTUDIANTE", StringComparison.OrdinalIgnoreCase);

                    int cantGrupos = gruposPorPersona.TryGetValue(per.PersonaId, out var cg) ? cg : 0;

                    string ultimoAccesoTexto = "Sin marcaciones";
                    if (ultimoAccesoPorPersona.TryGetValue(per.PersonaId, out var ultReg))
                    {
                        string punto = string.Empty;
                        if (mapaLectores.TryGetValue(ultReg.LectorId, out var lec) &&
                            mapaAreas.TryGetValue(lec.AreaId, out var area))
                        {
                            punto = string.IsNullOrWhiteSpace(area.CodigoAula) ? area.Nombre : area.CodigoAula;
                        }

                        string res = ultReg.Autorizado ? "OK" : "Denegado";
                        ultimoAccesoTexto = string.IsNullOrWhiteSpace(punto)
                            ? $"{ultReg.FechaHora:dd/MM HH:mm} ({res})"
                            : $"{ultReg.FechaHora:dd/MM HH:mm} · {punto} ({res})";
                    }

                    listaPersonas.Add(new PersonaResumenDashboardItem
                    {
                        NombreCompleto = $"{per.Nombre} {per.Apellidos}".Trim(),
                        Carnet = string.IsNullOrWhiteSpace(per.NumeroCarnet) ? "—" : per.NumeroCarnet,
                        TipoPersona = tipo,
                        CategoriaFiltro = esDoc ? "Docentes" : (esEst ? "Estudiantes" : "Otros"),
                        RolBg = esDoc ? "#163F4C" : (esEst ? "#133A2B" : "#283548"),
                        RolFg = esDoc ? "#38F2FA" : (esEst ? "#1EE69B" : "#CBD5E1"),
                        GruposAsignados = cantGrupos == 1 ? "1 grupo" : $"{cantGrupos} grupos",
                        UltimoAcceso = ultimoAccesoTexto
                    });
                }

                _todasLasPersonasResumen = listaPersonas;
                AplicarFiltroPersonas();

                // ---------------------------------------------------------
                // 4. ALERTAS RECIENTES DE SEGURIDAD
                // ---------------------------------------------------------
                AlertasRecientes.Clear();
                var ultimosDenegados = registros
                    .Where(r => !r.Autorizado)
                    .OrderByDescending(r => r.FechaHora)
                    .Take(4)
                    .ToList();

                if (ultimosDenegados.Count == 0)
                {
                    AlertasRecientes.Add(new AlertaDashboardItem
                    {
                        Title = "Sin Novedades Críticas",
                        Description = "No se registran accesos denegados en el historial",
                        Time = "Al día",
                        AlertColor = "#1EE69B"
                    });
                }
                else
                {
                    foreach (var den in ultimosDenegados)
                    {
                        string punto = $"Lector #{den.LectorId}";
                        if (mapaLectores.TryGetValue(den.LectorId, out var lec) &&
                            mapaAreas.TryGetValue(lec.AreaId, out var area))
                        {
                            punto = string.IsNullOrWhiteSpace(area.CodigoAula) ? area.Nombre : area.CodigoAula;
                        }

                        string motivo = string.IsNullOrWhiteSpace(den.MotivoDenegacion)
                            ? "Acceso rechazado"
                            : den.MotivoDenegacion;

                        bool esBloqueo = motivo.Contains("BLOQUEADO", StringComparison.OrdinalIgnoreCase)
                                         || motivo.Contains("SUSPENDIDO", StringComparison.OrdinalIgnoreCase);

                        AlertasRecientes.Add(new AlertaDashboardItem
                        {
                            Title = esBloqueo ? "Usuario Inhabilitado" : "Ingreso Denegado",
                            Description = $"{punto} · {motivo}",
                            Time = den.FechaHora.ToString("dd/MM HH:mm"),
                            AlertColor = esBloqueo ? "#FFC15E" : "#FF6B7D"
                        });
                    }
                }

                UltimaActualizacionTexto = $"Sincronizado {ahora:HH:mm:ss}";
            }
            catch (Exception ex)
            {
                UltimaActualizacionTexto = "Error de conexión";
                MessageBox.Show($"Error al cargar el resumen del Dashboard: {ex.Message}",
                    "Dashboard", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void AplicarFiltroGrupos()
        {
            GruposResumen.Clear();
            var filtrados = FiltroTipoGrupo == "Todos"
                ? _todosLosGruposResumen
                : _todosLosGruposResumen.Where(g => g.CategoriaFiltro.Equals(FiltroTipoGrupo, StringComparison.OrdinalIgnoreCase));

            foreach (var item in filtrados)
                GruposResumen.Add(item);
        }

        private void AplicarFiltroPersonas()
        {
            PersonasResumen.Clear();
            var filtrados = FiltroTipoPersona == "Todos"
                ? _todasLasPersonasResumen
                : _todasLasPersonasResumen.Where(p => p.CategoriaFiltro.Equals(FiltroTipoPersona, StringComparison.OrdinalIgnoreCase));

            foreach (var item in filtrados)
                PersonasResumen.Add(item);
        }

        // =========================================================
        // HELPERS
        // =========================================================
        private static async Task<List<object>> CargarCatalogoReflexionAsync(params string[] daoClassNames)
        {
            var listaSalida = new List<object>();
            var asm = typeof(AreaApiDao).Assembly;

            foreach (var daoName in daoClassNames)
            {
                try
                {
                    var daoType = asm.GetType($"CD.Repositories.{daoName}");
                    if (daoType == null) continue;

                    var instance = Activator.CreateInstance(daoType);
                    var metodo = daoType.GetMethod("ObtenerTodos");
                    if (instance == null || metodo == null) continue;

                    if (metodo.Invoke(instance, null) is Task task)
                    {
                        await task.ConfigureAwait(false);
                        if (task.GetType().GetProperty("Result")?.GetValue(task) is IEnumerable items)
                        {
                            foreach (var item in items)
                                listaSalida.Add(item);
                        }
                        return listaSalida;
                    }
                }
                catch
                {
                    // Probar siguiente nombre
                }
            }
            return listaSalida;
        }

        private static Dictionary<int, string> ConstruirMapaNombres(List<object> items, string idPropName, params string[] nameProps)
        {
            var mapa = new Dictionary<int, string>();
            foreach (var item in items)
            {
                int id = LeerIntPropiedad(item, idPropName);
                string nombre = LeerStringPropiedad(item, nameProps);
                if (id > 0 && !string.IsNullOrWhiteSpace(nombre))
                    mapa[id] = nombre;
            }
            return mapa;
        }

        private static int LeerIntPropiedad(object obj, params string[] nombres)
        {
            var t = obj.GetType();
            foreach (var n in nombres)
            {
                var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.Instance);
                if (p?.GetValue(obj) is int val) return val;
            }
            return 0;
        }

        private static string LeerStringPropiedad(object obj, params string[] nombres)
        {
            var t = obj.GetType();
            foreach (var n in nombres)
            {
                var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.Instance);
                if (p?.GetValue(obj) is string val && !string.IsNullOrWhiteSpace(val)) return val;
            }
            return string.Empty;
        }
    }

    public class GrupoResumenDashboardItem
    {
        public int GrupoId { get; set; }
        public string NombreGrupo { get; set; } = string.Empty;
        public string TipoGrupo { get; set; } = string.Empty;
        public string CategoriaFiltro { get; set; } = "Académicos";
        public string BadgeBg { get; set; } = "#14354B";
        public string BadgeBorder { get; set; } = "#286C96";
        public string BadgeFg { get; set; } = "#5CC8FF";
        public string MateriaActividad { get; set; } = string.Empty;
        public string DocenteResponsable { get; set; } = string.Empty;
        public string CantidadIntegrantes { get; set; } = string.Empty;
        public bool EstaActivo { get; set; }
    }

    public class PersonaResumenDashboardItem
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Carnet { get; set; } = string.Empty;
        public string TipoPersona { get; set; } = string.Empty;
        public string CategoriaFiltro { get; set; } = "Otros";
        public string RolBg { get; set; } = "#163F4C";
        public string RolFg { get; set; } = "#38F2FA";
        public string GruposAsignados { get; set; } = string.Empty;
        public string UltimoAcceso { get; set; } = string.Empty;
    }

    public class AlertaDashboardItem
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string AlertColor { get; set; } = "#FF6B7D";
    }
}