using CD.DTOs;
using CD.Repositories;
using CN.Entidades;
using CN.Interfaces;
using Microsoft.Win32;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class ReservasEspecialesViewModel : ViewModelBase
    {
        private readonly IPasesEspecialesDao _pasesDao;
        private readonly IGrupoDao _grupoDao;
        private readonly IGrupoDetalleDao _grupoDetalleDao;
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;
        private readonly IAreaDao _areaDao;

        // Caches completos cargados desde API
        private List<ExternoAccesoGridItem> _todosAccesosExternos = new();
        private List<ExternoAccesoGridItem> _accesosExternosFiltrados = new();

        private List<ReservaPaseEspecialGridItem> _todosPasesEspeciales = new();
        private List<ReservaPaseEspecialGridItem> _pasesEspecialesFiltrados = new();

        // Colecciones enlazadas a las 2 tablas del reporte
        public ObservableCollection<ExternoAccesoGridItem> AccesosExternosPaginado { get; } = new();
        public ObservableCollection<ReservaPaseEspecialGridItem> PasesEspecialesPaginado { get; } = new();

        // Combos de filtro
        public ObservableCollection<string> ListaGruposExternos { get; } = new();
        public ObservableCollection<string> ListaLaboratoriosFiltro { get; } = new();
        public ObservableCollection<string> ListaEstadosFiltro { get; } =
            new()
            {
                "Todos los Estados",
                "En Curso",
                "Programado",
                "Concluido",
                "Inactivo"
            };

        // =========================================================
        // FILTROS SECCIÓN 1: GRUPOS DE TIPO EXTERNO
        // =========================================================
        private string _grupoExternoSeleccionado = "Todos los Grupos Externos";
        public string GrupoExternoSeleccionado
        {
            get => _grupoExternoSeleccionado;
            set
            {
                if (SetProperty(ref _grupoExternoSeleccionado, value))
                {
                    _paginaExternos = 1;
                    AplicarFiltrosExternos();
                }
            }
        }

        private string _fechaExternosTexto = string.Empty;
        public string FechaExternosTexto
        {
            get => _fechaExternosTexto;
            set => SetProperty(ref _fechaExternosTexto, value);
        }

        private string _busquedaExternosTexto = string.Empty;
        public string BusquedaExternosTexto
        {
            get => _busquedaExternosTexto;
            set
            {
                if (SetProperty(ref _busquedaExternosTexto, value))
                {
                    _paginaExternos = 1;
                    AplicarFiltrosExternos();
                }
            }
        }

        private ExternoAccesoGridItem? _externoSeleccionado;
        public ExternoAccesoGridItem? ExternoSeleccionado
        {
            get => _externoSeleccionado;
            set => SetProperty(ref _externoSeleccionado, value);
        }

        private int _paginaExternos = 1;
        private const int FilasPorPaginaExternos = 8;

        private int _externosVisiblesCount;
        public int ExternosVisiblesCount
        {
            get => _externosVisiblesCount;
            set => SetProperty(ref _externosVisiblesCount, value);
        }

        private int _totalExternosCount;
        public int TotalExternosCount
        {
            get => _totalExternosCount;
            set => SetProperty(ref _totalExternosCount, value);
        }

        // =========================================================
        // FILTROS SECCIÓN 2: PASES ESPECIALES
        // =========================================================
        private string _rangoFechasTexto = string.Empty;
        public string RangoFechasTexto
        {
            get => _rangoFechasTexto;
            set => SetProperty(ref _rangoFechasTexto, value);
        }

        private string _laboratorioFiltroSeleccionado = "Todos los Labs";
        public string LaboratorioFiltroSeleccionado
        {
            get => _laboratorioFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _laboratorioFiltroSeleccionado, value))
                {
                    _paginaPases = 1;
                    AplicarFiltrosPasesEspeciales();
                }
            }
        }

        private string _estadoFiltroSeleccionado = "Todos los Estados";
        public string EstadoFiltroSeleccionado
        {
            get => _estadoFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _estadoFiltroSeleccionado, value))
                {
                    _paginaPases = 1;
                    AplicarFiltrosPasesEspeciales();
                }
            }
        }

        private string _textoBusquedaPases = string.Empty;
        public string TextoBusquedaPases
        {
            get => _textoBusquedaPases;
            set
            {
                if (SetProperty(ref _textoBusquedaPases, value))
                {
                    _paginaPases = 1;
                    AplicarFiltrosPasesEspeciales();
                }
            }
        }

        private ReservaPaseEspecialGridItem? _paseSeleccionado;
        public ReservaPaseEspecialGridItem? PaseSeleccionado
        {
            get => _paseSeleccionado;
            set => SetProperty(ref _paseSeleccionado, value);
        }

        private int _paginaPases = 1;
        private const int FilasPorPaginaPases = 8;

        private int _registrosVisiblesCount;
        public int RegistrosVisiblesCount
        {
            get => _registrosVisiblesCount;
            set => SetProperty(ref _registrosVisiblesCount, value);
        }

        private int _totalRegistrosCount;
        public int TotalRegistrosCount
        {
            get => _totalRegistrosCount;
            set => SetProperty(ref _totalRegistrosCount, value);
        }

        // =========================================================
        // 4 TARJETAS KPI DE PASES ESPECIALES
        // =========================================================
        private int _totalReservasCount;
        public int TotalReservasCount
        {
            get => _totalReservasCount;
            set => SetProperty(ref _totalReservasCount, value);
        }

        private int _horasExtraordinariasCount;
        public int HorasExtraordinariasCount
        {
            get => _horasExtraordinariasCount;
            set => SetProperty(ref _horasExtraordinariasCount, value);
        }

        private string _labMasSolicitado = "Sin datos";
        public string LabMasSolicitado
        {
            get => _labMasSolicitado;
            set => SetProperty(ref _labMasSolicitado, value);
        }

        private string _tasaCumplimientoTexto = "0%";
        public string TasaCumplimientoTexto
        {
            get => _tasaCumplimientoTexto;
            set => SetProperty(ref _tasaCumplimientoTexto, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand FiltrarExternosCommand { get; }
        public ICommand ExportarExternosExcelCommand { get; }
        public ICommand PaginaAnteriorExternosCommand { get; }
        public ICommand PaginaSiguienteExternosCommand { get; }

        public ICommand FiltrarPasesCommand { get; }
        public ICommand ExportarExcelCommand { get; }
        public ICommand ExportarPdfOficialCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        public ReservasEspecialesViewModel()
            : this(
                new PasesEspecialesApiDao(),
                new GrupoApiDao(),
                new GrupoDetalleApiDao(),
                new RegistroAccesosApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao(),
                new AreaApiDao())
        {
        }

        public ReservasEspecialesViewModel(
            IPasesEspecialesDao pasesDao,
            IGrupoDao grupoDao,
            IGrupoDetalleDao grupoDetalleDao,
            IRegistroAccesoDao registroAccesoDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao,
            IAreaDao areaDao)
        {
            _pasesDao = pasesDao ?? throw new ArgumentNullException(nameof(pasesDao));
            _grupoDao = grupoDao ?? throw new ArgumentNullException(nameof(grupoDao));
            _grupoDetalleDao = grupoDetalleDao ?? throw new ArgumentNullException(nameof(grupoDetalleDao));
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));

            // Comandos Sección 1: Grupos Externos
            FiltrarExternosCommand = new RelayCommand(_ =>
            {
                _paginaExternos = 1;
                AplicarFiltrosExternos();
            });
            ExportarExternosExcelCommand = new RelayCommand(_ => ExportarCsvExternos());
            PaginaAnteriorExternosCommand = new RelayCommand(_ =>
            {
                if (_paginaExternos > 1)
                {
                    _paginaExternos--;
                    AplicarFiltrosExternos();
                }
            });
            PaginaSiguienteExternosCommand = new RelayCommand(_ =>
            {
                int maxPag = Math.Max(1, (int)Math.Ceiling((double)_accesosExternosFiltrados.Count / FilasPorPaginaExternos));
                if (_paginaExternos < maxPag)
                {
                    _paginaExternos++;
                    AplicarFiltrosExternos();
                }
            });

            // Comandos Sección 2: Pases Especiales
            FiltrarPasesCommand = new RelayCommand(_ =>
            {
                _paginaPases = 1;
                AplicarFiltrosPasesEspeciales();
            });
            ExportarExcelCommand = new RelayCommand(_ => ExportarPasesEspeciales("csv"));
            ExportarPdfOficialCommand = new RelayCommand(_ => ExportarPasesEspeciales("pdf"));
            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaPases > 1)
                {
                    _paginaPases--;
                    AplicarFiltrosPasesEspeciales();
                }
            });
            PaginaSiguienteCommand = new RelayCommand(_ =>
            {
                int maxPag = Math.Max(1, (int)Math.Ceiling((double)_pasesEspecialesFiltrados.Count / FilasPorPaginaPases));
                if (_paginaPases < maxPag)
                {
                    _paginaPases++;
                    AplicarFiltrosPasesEspeciales();
                }
            });
        }

        // =========================================================
        // CARGA GENERAL DESDE EL BACKEND
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var pasesTask = _pasesDao.ObtenerTodos();
                var gruposTask = _grupoDao.ObtenerTodos();
                var detallesTask = _grupoDetalleDao.ObtenerTodos();
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();
                var externosTask = CargarExternosApiAsync();

                await Task.WhenAll(
                    pasesTask,
                    gruposTask,
                    detallesTask,
                    registrosTask,
                    personasTask,
                    lectoresTask,
                    areasTask,
                    externosTask);

                var pases = pasesTask.Result ?? new List<PasesEspeciales>();
                var grupos = gruposTask.Result ?? new List<Grupo>();
                var detalles = detallesTask.Result ?? new List<GrupoDetalle>();
                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();
                var areas = areasTask.Result ?? new List<Area>();
                var externosMapa = externosTask.Result;

                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);
                var mapaLectores = lectores.ToDictionary(l => l.LectorId, l => l);
                var mapaAreas = areas.ToDictionary(a => a.AreaId, a => a);

                // =====================================================
                // SECCIÓN 1: CONSTRUIR ACCESOS DE GRUPOS TIPO EXTERNO
                // =====================================================
                var gruposExternos = grupos
                    .Where(g => EsGrupoExterno(g.TipoGrupo))
                    .ToList();

                var mapaGrupoExternoNombre = new Dictionary<int, string>();
                foreach (var g in gruposExternos)
                {
                    string nombreExt = externosMapa.TryGetValue(g.GrupoId, out var extNm) && !string.IsNullOrWhiteSpace(extNm)
                        ? $"{g.Descripcion} ({extNm})"
                        : g.Descripcion;
                    mapaGrupoExternoNombre[g.GrupoId] = nombreExt;
                }

                ListaGruposExternos.Clear();
                ListaGruposExternos.Add("Todos los Grupos Externos");
                foreach (var nombre in mapaGrupoExternoNombre.Values.OrderBy(n => n))
                    ListaGruposExternos.Add(nombre);

                _grupoExternoSeleccionado = "Todos los Grupos Externos";
                OnPropertyChanged(nameof(GrupoExternoSeleccionado));

                var gruposPorPersona = detalles
                    .Where(d => mapaGrupoExternoNombre.ContainsKey(d.GrupoId) && EsDetalleActivo(d.Estado))
                    .GroupBy(d => d.PersonaId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => x.GrupoId).Distinct().ToList());

                var listaExternosConstruida = new List<ExternoAccesoGridItem>();

                foreach (var reg in registros.OrderByDescending(r => r.FechaHora))
                {
                    if (!gruposPorPersona.TryGetValue(reg.PersonaId, out var idsGruposPersona))
                        continue;

                    string nombrePersona = "Persona Desconocida";
                    string carnet = "-";
                    if (mapaPersonas.TryGetValue(reg.PersonaId, out var per))
                    {
                        nombrePersona = $"{per.Nombre} {per.Apellidos}".Trim();
                        carnet = string.IsNullOrWhiteSpace(per.NumeroCarnet) ? "-" : per.NumeroCarnet;
                    }

                    string ubicacion = $"Lector #{reg.LectorId}";
                    string tipoRegistro = "Entrada";

                    if (mapaLectores.TryGetValue(reg.LectorId, out var lec))
                    {
                        if (!string.IsNullOrWhiteSpace(lec.TipoAcceso))
                            tipoRegistro = lec.TipoAcceso;

                        if (mapaAreas.TryGetValue(lec.AreaId, out var area))
                        {
                            ubicacion = string.IsNullOrWhiteSpace(area.CodigoAula)
                                ? area.Nombre
                                : $"{area.Nombre} ({area.CodigoAula})";
                        }
                    }

                    foreach (int gId in idsGruposPersona)
                    {
                        listaExternosConstruida.Add(new ExternoAccesoGridItem
                        {
                            RegistroAccesoId = reg.RegistroAccesoId,
                            FechaHora = reg.FechaHora,
                            FechaHoraFormateada = reg.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                            GrupoExternoNombre = mapaGrupoExternoNombre[gId],
                            Carnet = carnet,
                            NombrePersona = nombrePersona,
                            Ubicacion = ubicacion,
                            TipoRegistro = tipoRegistro,
                            EsPermitido = reg.Autorizado
                        });
                    }
                }

                _todosAccesosExternos = listaExternosConstruida;
                AplicarFiltrosExternos();

                // =====================================================
                // SECCIÓN 2: CONSTRUIR HISTORIAL DE PASES ESPECIALES
                // =====================================================
                ListaLaboratoriosFiltro.Clear();
                ListaLaboratoriosFiltro.Add("Todos los Labs");
                foreach (var area in areas.OrderBy(a => a.Nombre))
                {
                    string etiqueta = string.IsNullOrWhiteSpace(area.CodigoAula)
                        ? area.Nombre
                        : $"{area.Nombre} ({area.CodigoAula})";
                    ListaLaboratoriosFiltro.Add(etiqueta);
                }

                _laboratorioFiltroSeleccionado = "Todos los Labs";
                OnPropertyChanged(nameof(LaboratorioFiltroSeleccionado));

                DateTime ahora = DateTime.Now;
                var listaPasesConstruida = new List<ReservaPaseEspecialGridItem>();

                foreach (var p in pases.OrderByDescending(x => x.FechaInicio))
                {
                    string responsable = $"Persona #{p.PersonaId}";
                    string carnetResp = "-";
                    if (mapaPersonas.TryGetValue(p.PersonaId, out var per))
                    {
                        responsable = $"{per.Nombre} {per.Apellidos}".Trim();
                        carnetResp = string.IsNullOrWhiteSpace(per.NumeroCarnet) ? "-" : per.NumeroCarnet;
                    }

                    string laboratorio = $"Lector #{p.LectorId}";
                    if (mapaLectores.TryGetValue(p.LectorId, out var lec) &&
                        mapaAreas.TryGetValue(lec.AreaId, out var area))
                    {
                        laboratorio = string.IsNullOrWhiteSpace(area.CodigoAula)
                            ? area.Nombre
                            : $"{area.Nombre} ({area.CodigoAula})";
                    }

                    string estadoPase;
                    if (!p.Estado)
                    {
                        estadoPase = "Inactivo";
                    }
                    else if (ahora < p.FechaInicio)
                    {
                        estadoPase = "Programado";
                    }
                    else if (ahora >= p.FechaInicio && ahora <= p.FechaFin)
                    {
                        estadoPase = "En Curso";
                    }
                    else
                    {
                        estadoPase = "Concluido";
                    }

                    double duracionHoras = Math.Max(0, (p.FechaFin - p.FechaInicio).TotalHours);

                    string fechaTexto = p.FechaInicio.Date == p.FechaFin.Date
                        ? p.FechaInicio.ToString("dd/MM/yyyy")
                        : $"{p.FechaInicio:dd/MM/yyyy} - {p.FechaFin:dd/MM/yyyy}";

                    listaPasesConstruida.Add(new ReservaPaseEspecialGridItem
                    {
                        PaseEspecialId = p.PaseEspecialId,
                        FechaInicio = p.FechaInicio,
                        FechaFin = p.FechaFin,
                        FechaFormateada = fechaTexto,
                        LaboratorioNombre = laboratorio,
                        EventoMotivo = string.IsNullOrWhiteSpace(p.Motivo) ? "Sin motivo especificado" : p.Motivo,
                        ResponsableNombre = responsable,
                        CarnetResponsable = carnetResp,
                        HorarioRango = $"{p.FechaInicio:HH:mm} - {p.FechaFin:HH:mm}",
                        EstadoReserva = estadoPase,
                        DuracionHoras = duracionHoras
                    });
                }

                _todosPasesEspeciales = listaPasesConstruida;
                AplicarFiltrosPasesEspeciales();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar Reportes de Externos y Pases Especiales: {ex.Message}",
                    "Reservas Especiales", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // FILTRADO SECCIÓN 1: GRUPOS EXTERNOS
        // =========================================================
        private void AplicarFiltrosExternos()
        {
            DateTime? fechaFiltro = null;
            if (!string.IsNullOrWhiteSpace(FechaExternosTexto) &&
                DateTime.TryParseExact(FechaExternosTexto.Trim(),
                    new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fParsed))
            {
                fechaFiltro = fParsed.Date;
            }

            string q = BusquedaExternosTexto?.Trim() ?? string.Empty;

            _accesosExternosFiltrados = _todosAccesosExternos.Where(item =>
            {
                if (!string.IsNullOrWhiteSpace(GrupoExternoSeleccionado) &&
                    GrupoExternoSeleccionado != "Todos los Grupos Externos" &&
                    !string.Equals(item.GrupoExternoNombre, GrupoExternoSeleccionado, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (fechaFiltro.HasValue && item.FechaHora.Date != fechaFiltro.Value)
                    return false;

                if (!string.IsNullOrEmpty(q))
                {
                    bool match =
                        item.NombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        item.Carnet.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        item.GrupoExternoNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        item.Ubicacion.Contains(q, StringComparison.OrdinalIgnoreCase);

                    if (!match) return false;
                }

                return true;
            }).ToList();

            TotalExternosCount = _accesosExternosFiltrados.Count;

            var pagina = _accesosExternosFiltrados
                .Skip((_paginaExternos - 1) * FilasPorPaginaExternos)
                .Take(FilasPorPaginaExternos)
                .ToList();

            AccesosExternosPaginado.Clear();
            foreach (var row in pagina)
                AccesosExternosPaginado.Add(row);

            ExternosVisiblesCount = AccesosExternosPaginado.Count;
        }

        // =========================================================
        // FILTRADO Y KPIs SECCIÓN 2: PASES ESPECIALES
        // =========================================================
        private void AplicarFiltrosPasesEspeciales()
        {
            DateTime? fechaInicio = null;
            DateTime? fechaFin = null;

            if (!string.IsNullOrWhiteSpace(RangoFechasTexto))
            {
                var partes = RangoFechasTexto.Split(new[] { '-', 'a' }, StringSplitOptions.RemoveEmptyEntries);
                if (partes.Length >= 1 &&
                    DateTime.TryParseExact(partes[0].Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var fi))
                {
                    fechaInicio = fi.Date;
                }

                if (partes.Length >= 2 &&
                    DateTime.TryParseExact(partes[1].Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var ff))
                {
                    fechaFin = ff.Date.AddDays(1).AddTicks(-1);
                }
                else if (fechaInicio.HasValue)
                {
                    fechaFin = fechaInicio.Value.AddDays(1).AddTicks(-1);
                }
            }

            string q = TextoBusquedaPases?.Trim() ?? string.Empty;

            _pasesEspecialesFiltrados = _todosPasesEspeciales.Where(p =>
            {
                if (fechaInicio.HasValue && p.FechaFin < fechaInicio.Value) return false;
                if (fechaFin.HasValue && p.FechaInicio > fechaFin.Value) return false;

                if (!string.IsNullOrWhiteSpace(LaboratorioFiltroSeleccionado) &&
                    LaboratorioFiltroSeleccionado != "Todos los Labs" &&
                    !string.Equals(p.LaboratorioNombre, LaboratorioFiltroSeleccionado, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (!string.IsNullOrWhiteSpace(EstadoFiltroSeleccionado) &&
                    EstadoFiltroSeleccionado != "Todos los Estados" &&
                    !string.Equals(p.EstadoReserva, EstadoFiltroSeleccionado, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (!string.IsNullOrEmpty(q))
                {
                    bool match =
                        p.ResponsableNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.CarnetResponsable.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.EventoMotivo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        p.LaboratorioNombre.Contains(q, StringComparison.OrdinalIgnoreCase);

                    if (!match) return false;
                }

                return true;
            }).ToList();

            TotalReservasCount = _pasesEspecialesFiltrados.Count;
            HorasExtraordinariasCount = (int)Math.Round(_pasesEspecialesFiltrados.Sum(x => x.DuracionHoras));

            var topLab = _pasesEspecialesFiltrados
                .GroupBy(x => x.LaboratorioNombre)
                .OrderByDescending(g => g.Count())
                .FirstOrDefault();

            LabMasSolicitado = topLab?.Key ?? "Sin datos";

            if (_pasesEspecialesFiltrados.Count > 0)
            {
                int activosOCumplidos = _pasesEspecialesFiltrados.Count(x => x.EstadoReserva != "Inactivo");
                int porcentaje = (int)Math.Round((double)activosOCumplidos * 100 / _pasesEspecialesFiltrados.Count);
                TasaCumplimientoTexto = $"{porcentaje}%";
            }
            else
            {
                TasaCumplimientoTexto = "0%";
            }

            TotalRegistrosCount = _pasesEspecialesFiltrados.Count;

            var pagina = _pasesEspecialesFiltrados
                .Skip((_paginaPases - 1) * FilasPorPaginaPases)
                .Take(FilasPorPaginaPases)
                .ToList();

            PasesEspecialesPaginado.Clear();
            foreach (var row in pagina)
                PasesEspecialesPaginado.Add(row);

            RegistrosVisiblesCount = PasesEspecialesPaginado.Count;
        }

        // =========================================================
        // EXPORTACIÓN CSV / REPORTE
        // =========================================================
        private void ExportarCsvExternos()
        {
            if (_accesosExternosFiltrados.Count == 0)
            {
                MessageBox.Show("No hay registros de grupos externos para exportar.",
                    "Exportar Grupos Externos", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                FileName = $"Accesos_Grupos_Externos_{DateTime.Now:yyyyMMdd_HHmm}",
                Filter = "Archivo Excel CSV (*.csv)|*.csv|Todos (*.*)|*.*"
            };

            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("Fecha y Hora;Grupo Externo;Carnet;Persona;Ubicacion;Tipo Registro;Estado");
            foreach (var r in _accesosExternosFiltrados)
            {
                sb.AppendLine($"{r.FechaHoraFormateada};{r.GrupoExternoNombre};{r.Carnet};{r.NombrePersona};{r.Ubicacion};{r.TipoRegistro};{(r.EsPermitido ? "Permitido" : "Denegado")}");
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Reporte de Grupos Externos exportado ({_accesosExternosFiltrados.Count} registros).",
                "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void ExportarPasesEspeciales(string formato)
        {
            if (_pasesEspecialesFiltrados.Count == 0)
            {
                MessageBox.Show("No hay pases especiales filtrados para exportar.",
                    "Exportar Pases Especiales", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                FileName = $"Pases_Especiales_{DateTime.Now:yyyyMMdd_HHmm}",
                Filter = formato == "pdf"
                    ? "Archivo de Reporte (*.html;*.pdf)|*.html|Todos (*.*)|*.*"
                    : "Archivo Excel CSV (*.csv)|*.csv|Todos (*.*)|*.*"
            };

            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("Fecha;Laboratorio;Evento / Motivo;Responsable;Carnet;Horario;Estado");
            foreach (var p in _pasesEspecialesFiltrados)
            {
                sb.AppendLine($"{p.FechaFormateada};{p.LaboratorioNombre};{p.EventoMotivo};{p.ResponsableNombre};{p.CarnetResponsable};{p.HorarioRango};{p.EstadoReserva}");
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show($"Reporte de Pases Especiales exportado ({_pasesEspecialesFiltrados.Count} registros).",
                "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // =========================================================
        // CARGA OPCIONAL DE NOMBRE DE EMPRESA / GRUPO EXTERNO
        // =========================================================
        private static async Task<Dictionary<int, string>> CargarExternosApiAsync()
        {
            var mapa = new Dictionary<int, string>();
            try
            {
                var asm = typeof(GrupoApiDao).Assembly;
                var daoType = asm.GetType("CD.Repositories.ExternoApiDao")
                              ?? asm.GetType("CD.Repositories.ExternosApiDao");

                if (daoType != null)
                {
                    var daoInstance = Activator.CreateInstance(daoType);
                    var metodo = daoType.GetMethod("ObtenerTodos");
                    if (daoInstance != null && metodo != null && metodo.Invoke(daoInstance, null) is Task task)
                    {
                        await task.ConfigureAwait(false);
                        var resObj = task.GetType().GetProperty("Result")?.GetValue(task);
                        if (resObj is IEnumerable lista)
                        {
                            foreach (var item in lista)
                            {
                                var idProp = item.GetType().GetProperty("GrupoId") ?? item.GetType().GetProperty("lGrupo_id");
                                var nmProp = item.GetType().GetProperty("NombreExterno")
                                             ?? item.GetType().GetProperty("Nombre")
                                             ?? item.GetType().GetProperty("sExterno_nm");

                                if (idProp?.GetValue(item) is int id && nmProp?.GetValue(item) is string nm && !string.IsNullOrWhiteSpace(nm))
                                {
                                    mapa[id] = nm;
                                }
                            }
                            return mapa;
                        }
                    }
                }

                var api = new ApiClient();
                var dtos = await api.GetAsync<List<ExternoDto>>("api/TblExterno/ObtenerTodos");
                if (dtos != null)
                {
                    foreach (var d in dtos)
                        mapa[d.lGrupo_id] = d.sExterno_nm;
                }
            }
            catch
            {
                // Opcional si la tabla Externo está vacía
            }

            return mapa;
        }

        private static bool EsGrupoExterno(string? tipoGrupo)
        {
            if (string.IsNullOrWhiteSpace(tipoGrupo)) return false;
            return tipoGrupo.Trim().ToUpperInvariant().Contains("EXTERN");
        }

        private static bool EsDetalleActivo(string? estado)
        {
            if (string.IsNullOrWhiteSpace(estado)) return true;
            string up = estado.Trim().ToUpperInvariant();
            return up != "INACTIVO" && up != "FALSE" && up != "0" && up != "BAJA";
        }
    }

    public sealed class ExternoAccesoGridItem
    {
        public int RegistroAccesoId { get; set; }
        public DateTime FechaHora { get; set; }
        public string FechaHoraFormateada { get; set; } = string.Empty;
        public string GrupoExternoNombre { get; set; } = string.Empty;
        public string Carnet { get; set; } = "-";
        public string NombrePersona { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string TipoRegistro { get; set; } = string.Empty;
        public bool EsPermitido { get; set; }
    }

    public sealed class ReservaPaseEspecialGridItem
    {
        public int PaseEspecialId { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string FechaFormateada { get; set; } = string.Empty;
        public string LaboratorioNombre { get; set; } = string.Empty;
        public string EventoMotivo { get; set; } = string.Empty;
        public string ResponsableNombre { get; set; } = string.Empty;
        public string CarnetResponsable { get; set; } = "-";
        public string HorarioRango { get; set; } = string.Empty;
        public string EstadoReserva { get; set; } = "Programado";
        public double DuracionHoras { get; set; }
    }
}