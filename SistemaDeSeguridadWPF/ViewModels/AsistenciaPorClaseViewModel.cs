using CD.Repositories;
using CN.Entidades;
using CN.Interfaces;
using Microsoft.Win32;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class AsistenciaPorClaseViewModel : ViewModelBase
    {
        private readonly IGrupoDao _grupoDao;
        private readonly IGrupoDetalleDao _grupoDetalleDao;
        private readonly IHorarioDao _horarioDao;
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;
        private readonly IAreaDao _areaDao;

        private List<GrupoOpcionItem> _todosGruposAcademicos = new();
        private List<AsistenciaClaseGridItem> _registrosSesionActual = new();

        public ObservableCollection<GrupoOpcionItem> GruposAcademicosFiltrados { get; } = new();
        public ObservableCollection<AsistenciaClaseGridItem> ListaAsistenciaFiltrada { get; } = new();

        // =========================================================
        // FILTROS DE BÚSQUEDA BAJO DEMANDA
        // =========================================================
        private string _textoBusquedaGrupo = string.Empty;
        public string TextoBusquedaGrupo
        {
            get => _textoBusquedaGrupo;
            set
            {
                if (SetProperty(ref _textoBusquedaGrupo, value))
                {
                    FiltrarComboGruposAcademicos();
                }
            }
        }

        private GrupoOpcionItem? _grupoSeleccionado;
        public GrupoOpcionItem? GrupoSeleccionado
        {
            get => _grupoSeleccionado;
            set => SetProperty(ref _grupoSeleccionado, value);
        }

        private string _fechaSesionTexto = DateTime.Now.ToString("dd/MM/yyyy");
        public string FechaSesionTexto
        {
            get => _fechaSesionTexto;
            set => SetProperty(ref _fechaSesionTexto, value);
        }

        private string _horarioClaseTexto = "Sin consultar";
        public string HorarioClaseTexto
        {
            get => _horarioClaseTexto;
            set => SetProperty(ref _horarioClaseTexto, value);
        }

        private string _textoBusquedaAlumno = string.Empty;
        public string TextoBusquedaAlumno
        {
            get => _textoBusquedaAlumno;
            set
            {
                if (SetProperty(ref _textoBusquedaAlumno, value))
                {
                    AplicarFiltroTablaLocal();
                }
            }
        }

        // =========================================================
        // PÍLDORAS DE FILTRO RÁPIDO (TODOS / PRESENTE / ATRASO / FALTA)
        // =========================================================
        private bool _filtroTodos = true;
        public bool FiltroTodos
        {
            get => _filtroTodos;
            set
            {
                if (SetProperty(ref _filtroTodos, value) && value)
                    AplicarFiltroTablaLocal();
            }
        }

        private bool _filtroPresente;
        public bool FiltroPresente
        {
            get => _filtroPresente;
            set
            {
                if (SetProperty(ref _filtroPresente, value) && value)
                    AplicarFiltroTablaLocal();
            }
        }

        private bool _filtroAtraso;
        public bool FiltroAtraso
        {
            get => _filtroAtraso;
            set
            {
                if (SetProperty(ref _filtroAtraso, value) && value)
                    AplicarFiltroTablaLocal();
            }
        }

        private bool _filtroFalta;
        public bool FiltroFalta
        {
            get => _filtroFalta;
            set
            {
                if (SetProperty(ref _filtroFalta, value) && value)
                    AplicarFiltroTablaLocal();
            }
        }

        // =========================================================
        // CONTADORES KPI
        // =========================================================
        private int _inscriptosTotalesCount;
        public int InscriptosTotalesCount
        {
            get => _inscriptosTotalesCount;
            set => SetProperty(ref _inscriptosTotalesCount, value);
        }

        private int _presentesCount;
        public int PresentesCount
        {
            get => _presentesCount;
            set => SetProperty(ref _presentesCount, value);
        }

        private int _atrasosCount;
        public int AtrasosCount
        {
            get => _atrasosCount;
            set => SetProperty(ref _atrasosCount, value);
        }

        private int _ausentesCount;
        public int AusentesCount
        {
            get => _ausentesCount;
            set => SetProperty(ref _ausentesCount, value);
        }

        private AsistenciaClaseGridItem? _estudianteSeleccionado;
        public AsistenciaClaseGridItem? EstudianteSeleccionado
        {
            get => _estudianteSeleccionado;
            set => SetProperty(ref _estudianteSeleccionado, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand BuscarAsistenciaCommand { get; }
        public ICommand ExportarPdfCommand { get; }
        public ICommand ExportarExcelCommand { get; }

        public AsistenciaPorClaseViewModel()
            : this(
                new GrupoApiDao(),
                new GrupoDetalleApiDao(),
                new HorarioApiDao(),
                new RegistroAccesosApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao(),
                new AreaApiDao())
        {
        }

        public AsistenciaPorClaseViewModel(
            IGrupoDao grupoDao,
            IGrupoDetalleDao grupoDetalleDao,
            IHorarioDao horarioDao,
            IRegistroAccesoDao registroAccesoDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao,
            IAreaDao areaDao)
        {
            _grupoDao = grupoDao ?? throw new ArgumentNullException(nameof(grupoDao));
            _grupoDetalleDao = grupoDetalleDao ?? throw new ArgumentNullException(nameof(grupoDetalleDao));
            _horarioDao = horarioDao ?? throw new ArgumentNullException(nameof(horarioDao));
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));

            BuscarAsistenciaCommand = new RelayCommand(async _ => await ConsultarAsistenciaPorGrupoAsync());
            ExportarPdfCommand = new RelayCommand(_ => ExportarReporte("pdf"));
            ExportarExcelCommand = new RelayCommand(_ => ExportarReporte("csv"));
        }

        // =========================================================
        // 1. CARGA INICIAL: SOLO CATÁLOGO DE GRUPOS ACADÉMICOS
        //    (NO CARGA LA TABLA HASTA QUE EL USUARIO BUSQUE)
        // =========================================================
        public async Task CargarGruposAcademicosAsync()
        {
            try
            {
                var grupos = await _grupoDao.ObtenerTodos() ?? new List<Grupo>();

                // 1. Intento estricto: Estado activo y TipoGrupo académico
                var academicos = grupos
                    .Where(g => ObtenerEstadoGrupo(g) && EsGrupoAcademico(ObtenerTipoGrupo(g)))
                    .Select(g => new GrupoOpcionItem
                    {
                        GrupoId = ObtenerIdGrupo(g),
                        Descripcion = ObtenerDescripcionGrupo(g)
                    })
                    .Where(item => item.GrupoId > 0 && !string.IsNullOrWhiteSpace(item.Descripcion))
                    .OrderBy(item => item.Descripcion)
                    .ToList();

                // 2. Respaldo: si TipoGrupo o Estado vinieron sin mapear desde la API,
                //    excluir únicamente los marcados explícitamente como "Externo"
                if (academicos.Count == 0 && grupos.Count > 0)
                {
                    academicos = grupos
                        .Where(g =>
                        {
                            string? tipo = ObtenerTipoGrupo(g);
                            return string.IsNullOrWhiteSpace(tipo) ||
                                   !tipo.Contains("Extern", StringComparison.OrdinalIgnoreCase);
                        })
                        .Select(g => new GrupoOpcionItem
                        {
                            GrupoId = ObtenerIdGrupo(g),
                            Descripcion = ObtenerDescripcionGrupo(g)
                        })
                        .Where(item => item.GrupoId > 0 && !string.IsNullOrWhiteSpace(item.Descripcion))
                        .OrderBy(item => item.Descripcion)
                        .ToList();
                }

                _todosGruposAcademicos = academicos;
                FiltrarComboGruposAcademicos();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar grupos académicos: {ex.Message}",
                    "Asistencia por Clase", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static bool EsGrupoAcademico(string? tipoGrupo)
        {
            if (string.IsNullOrWhiteSpace(tipoGrupo)) return false;

            string normalizado = tipoGrupo.Trim().ToUpperInvariant()
                .Replace("É", "E");

            return normalizado.Contains("ACADEMIC");
        }

        private void FiltrarComboGruposAcademicos()
        {
            string q = TextoBusquedaGrupo?.Trim() ?? string.Empty;

            var coincidencias = string.IsNullOrEmpty(q)
                ? _todosGruposAcademicos
                : _todosGruposAcademicos
                    .Where(g => g.Descripcion.Contains(q, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            GruposAcademicosFiltrados.Clear();
            foreach (var g in coincidencias)
            {
                GruposAcademicosFiltrados.Add(new GrupoOpcionItem
                {
                    GrupoId = g.GrupoId,
                    Descripcion = g.Descripcion
                });
            }

            if (GruposAcademicosFiltrados.Count == 1)
            {
                GrupoSeleccionado = GruposAcademicosFiltrados[0];
            }
            else if (GrupoSeleccionado != null && !GruposAcademicosFiltrados.Any(x => x.GrupoId == GrupoSeleccionado.GrupoId))
            {
                GrupoSeleccionado = GruposAcademicosFiltrados.FirstOrDefault();
            }
        }

        // =========================================================
        // 2. CONSULTA BAJO DEMANDA AL PRESIONAR BUSCAR / FILTRAR
        // =========================================================
        public async Task ConsultarAsistenciaPorGrupoAsync()
        {
            if (GrupoSeleccionado == null && GruposAcademicosFiltrados.Count > 0)
            {
                GrupoSeleccionado = GruposAcademicosFiltrados[0];
            }

            if (GrupoSeleccionado == null)
            {
                MessageBox.Show("Seleccione o busque un grupo académico válido antes de consultar.",
                    "Asistencia por Clase", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!DateTime.TryParseExact(FechaSesionTexto?.Trim(),
                new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaSesion))
            {
                MessageBox.Show("Ingrese una fecha válida en formato dd/mm/aaaa.",
                    "Asistencia por Clase", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var detallesTask = _grupoDetalleDao.ObtenerTodos();
                var horariosTask = _horarioDao.ObtenerTodos();
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();

                await Task.WhenAll(detallesTask, horariosTask, registrosTask, personasTask, lectoresTask, areasTask);

                var detalles = detallesTask.Result ?? new List<GrupoDetalle>();
                var horarios = horariosTask.Result ?? new List<Horario>();
                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();
                var areas = areasTask.Result ?? new List<Area>();

                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);
                var mapaLectores = lectores.ToDictionary(l => l.LectorId, l => l);
                var mapaAreas = areas.ToDictionary(a => a.AreaId, a => a);
                var mapaCredenciales = await IntentarCargarCredencialesPorPersonaAsync();

                // 1. Obtener miembros inscritos activos en el grupo académico seleccionado
                var inscritosGrupo = detalles
                    .Where(d => d.GrupoId == GrupoSeleccionado.GrupoId && EsDetalleActivo(d.Estado))
                    .GroupBy(d => d.PersonaId)
                    .Select(g => g.First())
                    .ToList();

                // 2. Obtener el horario correspondiente al grupo / fecha
                var horarioSesion = ObtenerHorarioDelGrupo(horarios, GrupoSeleccionado.GrupoId, fechaSesion);

                TimeSpan? horaEntradaLimite = null;
                int? areaObjetivoId = null;

                if (horarioSesion != null)
                {
                    DateTime inicio = ObtenerFechaInicioHorario(horarioSesion);
                    DateTime fin = ObtenerFechaFinHorario(horarioSesion);
                    areaObjetivoId = ObtenerAreaIdHorario(horarioSesion);

                    if (inicio != default)
                    {
                        horaEntradaLimite = inicio.TimeOfDay;
                        string aulaNombre = areaObjetivoId.HasValue && mapaAreas.TryGetValue(areaObjetivoId.Value, out var ar)
                            ? $" | {ar.Nombre}"
                            : string.Empty;

                        HorarioClaseTexto = fin != default
                            ? $"{inicio:HH:mm} - {fin:HH:mm}{aulaNombre}"
                            : $"{inicio:HH:mm}{aulaNombre}";
                    }
                }
                else
                {
                    HorarioClaseTexto = "Sin horario configurado";
                }

                // 3. Filtrar accesos autorizados de la fecha seleccionada
                var accesosDelDia = registros
                    .Where(r => r.Autorizado && r.FechaHora.Date == fechaSesion.Date)
                    .OrderBy(r => r.FechaHora)
                    .ToList();

                // 4. Construir planilla por cada integrante del grupo académico
                var listaConstruida = new List<AsistenciaClaseGridItem>();

                foreach (var detalle in inscritosGrupo)
                {
                    if (!mapaPersonas.TryGetValue(detalle.PersonaId, out var persona))
                        continue;

                    string carnet = string.IsNullOrWhiteSpace(persona.NumeroCarnet) ? "-" : persona.NumeroCarnet;
                    string nombreCompleto = $"{persona.Nombre} {persona.Apellidos}".Trim();

                    // Filtrar accesos de esta persona en el día (priorizando el área del horario si existe)
                    var accesosPersona = accesosDelDia
                        .Where(r => r.PersonaId == persona.PersonaId)
                        .ToList();

                    if (areaObjetivoId.HasValue && areaObjetivoId.Value > 0)
                    {
                        var enArea = accesosPersona
                            .Where(r => mapaLectores.TryGetValue(r.LectorId, out var lec) && lec.AreaId == areaObjetivoId.Value)
                            .ToList();

                        if (enArea.Count > 0)
                            accesosPersona = enArea;
                    }

                    // Buscar marcación de Entrada (o la primera marcación del día) y última marcación (Salida)
                    var marcacionEntrada = accesosPersona.FirstOrDefault(r =>
                        mapaLectores.TryGetValue(r.LectorId, out var lec) &&
                        !string.IsNullOrWhiteSpace(lec.TipoAcceso) &&
                        lec.TipoAcceso.Contains("Entrada", StringComparison.OrdinalIgnoreCase))
                        ?? accesosPersona.FirstOrDefault();

                    var marcacionSalida = accesosPersona.LastOrDefault(r =>
                        mapaLectores.TryGetValue(r.LectorId, out var lec) &&
                        !string.IsNullOrWhiteSpace(lec.TipoAcceso) &&
                        lec.TipoAcceso.Contains("Salida", StringComparison.OrdinalIgnoreCase));

                    string fechaHoraTexto = "--/--/---- --:--:--";
                    string tipoRegistroTexto = "-";
                    string metodoAccesoTexto = "Sin registro";
                    string estadoAsistencia = "Falta";

                    if (marcacionEntrada != null)
                    {
                        fechaHoraTexto = marcacionEntrada.FechaHora.ToString("dd/MM/yyyy HH:mm:ss");

                        string tipoEntrada = "Entrada";
                        if (mapaLectores.TryGetValue(marcacionEntrada.LectorId, out var lecEnt) &&
                            !string.IsNullOrWhiteSpace(lecEnt.TipoAcceso))
                        {
                            tipoEntrada = lecEnt.TipoAcceso;
                        }

                        tipoRegistroTexto = marcacionSalida != null
                            ? $"{tipoEntrada} / Salida ({marcacionSalida.FechaHora:HH:mm})"
                            : tipoEntrada;

                        metodoAccesoTexto = mapaCredenciales.TryGetValue(persona.PersonaId, out var uid) && !string.IsNullOrWhiteSpace(uid)
                            ? $"Tarjeta RFID ({uid})"
                            : "Tarjeta RFID";

                        // Comparación contra la hora de entrada del grupo
                        if (horaEntradaLimite.HasValue)
                        {
                            estadoAsistencia = marcacionEntrada.FechaHora.TimeOfDay <= horaEntradaLimite.Value
                                ? "Presente"
                                : "Atraso";
                        }
                        else
                        {
                            estadoAsistencia = "Presente";
                        }
                    }

                    listaConstruida.Add(new AsistenciaClaseGridItem
                    {
                        PersonaId = persona.PersonaId,
                        CarnetRU = carnet,
                        NombreEstudiante = nombreCompleto,
                        FechaHoraFormateada = fechaHoraTexto,
                        TipoRegistro = tipoRegistroTexto,
                        EstadoAsistencia = estadoAsistencia,
                        MetodoAcceso = metodoAccesoTexto
                    });
                }

                _registrosSesionActual = listaConstruida
                    .OrderBy(x => x.NombreEstudiante)
                    .ToList();

                // Actualizar KPIs
                InscriptosTotalesCount = _registrosSesionActual.Count;
                PresentesCount = _registrosSesionActual.Count(x => x.EstadoAsistencia == "Presente");
                AtrasosCount = _registrosSesionActual.Count(x => x.EstadoAsistencia == "Atraso");
                AusentesCount = _registrosSesionActual.Count(x => x.EstadoAsistencia == "Falta");

                AplicarFiltroTablaLocal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al consultar la asistencia del grupo: {ex.Message}",
                    "Asistencia por Clase", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AplicarFiltroTablaLocal()
        {
            string q = TextoBusquedaAlumno?.Trim() ?? string.Empty;

            var filtrados = _registrosSesionActual.Where(item =>
            {
                if (FiltroPresente && item.EstadoAsistencia != "Presente") return false;
                if (FiltroAtraso && item.EstadoAsistencia != "Atraso") return false;
                if (FiltroFalta && item.EstadoAsistencia != "Falta") return false;

                if (!string.IsNullOrEmpty(q))
                {
                    bool coincide =
                        item.NombreEstudiante.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        item.CarnetRU.Contains(q, StringComparison.OrdinalIgnoreCase);

                    if (!coincide) return false;
                }

                return true;
            }).ToList();

            ListaAsistenciaFiltrada.Clear();
            foreach (var item in filtrados)
                ListaAsistenciaFiltrada.Add(item);
        }

        private void ExportarReporte(string formato)
        {
            if (ListaAsistenciaFiltrada.Count == 0)
            {
                MessageBox.Show("No hay registros de asistencia para exportar.",
                    "Exportar Reporte", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string nombreGrupo = GrupoSeleccionado?.Descripcion.Replace(" ", "_") ?? "Grupo";
            var dlg = new SaveFileDialog
            {
                FileName = $"Asistencia_{nombreGrupo}_{DateTime.Now:yyyyMMdd_HHmm}",
                Filter = formato == "pdf"
                    ? "Archivo de Reporte (*.html;*.pdf)|*.html|Todos (*.*)|*.*"
                    : "Archivo Excel CSV (*.csv)|*.csv|Todos (*.*)|*.*"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Carnet / RU;Nombre;Fecha y Hora;Tipo Registro;Estado de Asistencia;Metodo de Acceso");
                foreach (var r in ListaAsistenciaFiltrada)
                {
                    sb.AppendLine($"{r.CarnetRU};{r.NombreEstudiante};{r.FechaHoraFormateada};{r.TipoRegistro};{r.EstadoAsistencia};{r.MetodoAcceso}");
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show($"Planilla exportada correctamente ({ListaAsistenciaFiltrada.Count} registros) en:\n{dlg.FileName}",
                    "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar el archivo: {ex.Message}",
                    "Exportar Reporte", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // HELPERS DE MAPEO FLEXIBLE SOBRE GRUPO, HORARIO Y DETALLE
        // =========================================================
        private static int ObtenerIdGrupo(Grupo g)
        {
            var prop = g.GetType().GetProperty("GrupoId", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("lGrupo_id", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("Id", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(g) is int id ? id : 0;
        }

        private static string ObtenerDescripcionGrupo(Grupo g)
        {
            var prop = g.GetType().GetProperty("Descripcion", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("sGrupo_descripcion", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("Nombre", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(g)?.ToString()?.Trim() ?? string.Empty;
        }

        private static string? ObtenerTipoGrupo(Grupo g)
        {
            var prop = g.GetType().GetProperty("TipoGrupo", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("sGrupo_tipo_grupo", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(g)?.ToString();
        }

        private static bool ObtenerEstadoGrupo(Grupo g)
        {
            var prop = g.GetType().GetProperty("Estado", BindingFlags.Public | BindingFlags.Instance)
                       ?? g.GetType().GetProperty("sGrupo_estado", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(g) is bool b && b;
        }

        private static bool EsDetalleActivo(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return true;
            string up = estado.Trim().ToUpperInvariant();
            return up != "INACTIVO" && up != "FALSE" && up != "0" && up != "BAJA";
        }

        private static Horario? ObtenerHorarioDelGrupo(List<Horario> horarios, int grupoId, DateTime fechaSesion)
        {
            var propGrupo = typeof(Horario).GetProperty("GrupoId", BindingFlags.Public | BindingFlags.Instance);
            IEnumerable<Horario> candidatos = horarios;

            if (propGrupo != null)
            {
                var porGrupo = horarios
                    .Where(h => propGrupo.GetValue(h) is int gId && gId == grupoId)
                    .ToList();

                if (porGrupo.Count > 0)
                    candidatos = porGrupo;
            }

            var exactoFecha = candidatos.FirstOrDefault(h => ObtenerFechaInicioHorario(h).Date == fechaSesion.Date);
            if (exactoFecha != null) return exactoFecha;

            var mismoDiaSemana = candidatos.FirstOrDefault(h => ObtenerFechaInicioHorario(h).DayOfWeek == fechaSesion.DayOfWeek);
            return mismoDiaSemana ?? candidatos.FirstOrDefault();
        }

        private static DateTime ObtenerFechaInicioHorario(Horario h)
        {
            var prop = h.GetType().GetProperty("FechaInicio", BindingFlags.Public | BindingFlags.Instance)
                       ?? h.GetType().GetProperty("sHorario_fecha_inicio", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(h) is DateTime dt ? dt : default;
        }

        private static DateTime ObtenerFechaFinHorario(Horario h)
        {
            var prop = h.GetType().GetProperty("FechaFin", BindingFlags.Public | BindingFlags.Instance)
                       ?? h.GetType().GetProperty("sHorario_fecha_fin", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(h) is DateTime dt ? dt : default;
        }

        private static int? ObtenerAreaIdHorario(Horario h)
        {
            var prop = h.GetType().GetProperty("AreaId", BindingFlags.Public | BindingFlags.Instance)
                       ?? h.GetType().GetProperty("lArea_id", BindingFlags.Public | BindingFlags.Instance);
            return prop?.GetValue(h) is int id ? id : null;
        }

        private static async Task<Dictionary<int, string>> IntentarCargarCredencialesPorPersonaAsync()
        {
            var mapa = new Dictionary<int, string>();
            try
            {
                var daoType = typeof(RegistroAccesosApiDao).Assembly.GetType("CD.Repositories.CredencialesApiDao");
                if (daoType == null) return mapa;

                var daoInstance = Activator.CreateInstance(daoType);
                var metodo = daoType.GetMethod("ObtenerTodos");
                if (daoInstance == null || metodo == null) return mapa;

                if (metodo.Invoke(daoInstance, null) is Task task)
                {
                    await task.ConfigureAwait(false);
                    var resultProp = task.GetType().GetProperty("Result");
                    if (resultProp?.GetValue(task) is System.Collections.IEnumerable lista)
                    {
                        foreach (var item in lista)
                        {
                            var pIdProp = item.GetType().GetProperty("PersonaId");
                            var uidProp = item.GetType().GetProperty("CodigoRfid")
                                          ?? item.GetType().GetProperty("Uid")
                                          ?? item.GetType().GetProperty("Codigo");

                            if (pIdProp?.GetValue(item) is int pId && uidProp?.GetValue(item) is string uid && !string.IsNullOrWhiteSpace(uid))
                            {
                                mapa[pId] = uid;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Opcional si CredencialesApiDao no está disponible
            }
            return mapa;
        }
    }

    public sealed class GrupoOpcionItem
    {
        public int GrupoId { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public override string ToString() => Descripcion;
    }

    public sealed class AsistenciaClaseGridItem
    {
        public int PersonaId { get; set; }
        public string CarnetRU { get; set; } = "-";
        public string NombreEstudiante { get; set; } = string.Empty;
        public string FechaHoraFormateada { get; set; } = "--/--/---- --:--:--";
        public string TipoRegistro { get; set; } = "-";
        public string EstadoAsistencia { get; set; } = "Falta";
        public string MetodoAcceso { get; set; } = "Sin registro";
    }
}