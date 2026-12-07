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
    public class HistorialAccesosViewModel : ViewModelBase
    {
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;
        private readonly IAreaDao _areaDao;
        private readonly IEdificioDao _edificioDao;
        private readonly ITiposAccesoDao _tiposAccesoDao;

        private List<HistorialAccesoGridItem> _todosLosRegistros = new();
        private List<HistorialAccesoGridItem> _registrosFiltrados = new();
        private List<Area> _areasCache = new();
        private List<Edificio> _edificiosCache = new();

        public ObservableCollection<HistorialAccesoGridItem> HistorialAccesosPaginado { get; } = new();

        public ObservableCollection<string> ListaEdificios { get; } = new();
        public ObservableCollection<string> ListaUbicaciones { get; } = new();

        public ObservableCollection<string> ListaEstados { get; } =
            new()
            {
                "Todos",
                "Permitido",
                "Denegado"
            };

        public ObservableCollection<string> ListaMotivosRechazo { get; } =
            new()
            {
                "Todos",
                "BLOQUEADO",
                "NO PERMITIDO",
                "SUSPENDIDO"
            };

        public ObservableCollection<int> OpcionesFilasPorPagina { get; } = new() { 10, 20, 50, 100 };

        // =========================================================
        // FILTROS DE BÚSQUEDA
        // =========================================================
        private string _rangoFechaTexto = string.Empty;
        public string RangoFechaTexto
        {
            get => _rangoFechaTexto;
            set => SetProperty(ref _rangoFechaTexto, value);
        }

        private string _edificioSeleccionado = "Todos los Edificios";
        public string EdificioSeleccionado
        {
            get => _edificioSeleccionado;
            set
            {
                if (SetProperty(ref _edificioSeleccionado, value))
                {
                    ActualizarComboUbicacionesPorEdificio();
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        private string _ubicacionSeleccionada = "Todas las Ubicaciones";
        public string UbicacionSeleccionada
        {
            get => _ubicacionSeleccionada;
            set
            {
                if (SetProperty(ref _ubicacionSeleccionada, value))
                {
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        private string _estadoSeleccionado = "Todos";
        public string EstadoSeleccionado
        {
            get => _estadoSeleccionado;
            set
            {
                if (SetProperty(ref _estadoSeleccionado, value))
                {
                    if (value == "Permitido" && _motivoRechazoSeleccionado != "Todos")
                    {
                        _motivoRechazoSeleccionado = "Todos";
                        OnPropertyChanged(nameof(MotivoRechazoSeleccionado));
                    }

                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        private string _motivoRechazoSeleccionado = "Todos";
        public string MotivoRechazoSeleccionado
        {
            get => _motivoRechazoSeleccionado;
            set
            {
                if (SetProperty(ref _motivoRechazoSeleccionado, value))
                {
                    if (!string.IsNullOrWhiteSpace(value) && value != "Todos" && _estadoSeleccionado != "Denegado")
                    {
                        _estadoSeleccionado = "Denegado";
                        OnPropertyChanged(nameof(EstadoSeleccionado));
                    }

                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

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

        private HistorialAccesoGridItem? _registroSeleccionado;
        public HistorialAccesoGridItem? RegistroSeleccionado
        {
            get => _registroSeleccionado;
            set => SetProperty(ref _registroSeleccionado, value);
        }

        // =========================================================
        // PAGINACIÓN
        // =========================================================
        private int _paginaActual = 1;
        public int PaginaActual
        {
            get => _paginaActual;
            set => SetProperty(ref _paginaActual, value);
        }

        private int _totalPaginas = 1;
        public int TotalPaginas
        {
            get => _totalPaginas;
            set => SetProperty(ref _totalPaginas, value);
        }

        private int _filasPorPagina = 10;
        public int FilasPorPagina
        {
            get => _filasPorPagina;
            set
            {
                if (SetProperty(ref _filasPorPagina, value))
                {
                    _paginaActual = 1;
                    AplicarFiltrosYPaginacion();
                }
            }
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand FiltrarCommand { get; }
        public ICommand ExportarPdfCommand { get; }
        public ICommand ExportarExcelCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }
        public ICommand IrPaginaCommand { get; }
        public ICommand IrUltimaPaginaCommand { get; }

        public HistorialAccesosViewModel()
            : this(
                new RegistroAccesosApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao(),
                new AreaApiDao(),
                new EdificioApiDao(),
                new TiposAccesoApiDao())
        {
        }

        public HistorialAccesosViewModel(
            IRegistroAccesoDao registroAccesoDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao,
            IAreaDao areaDao,
            IEdificioDao edificioDao,
            ITiposAccesoDao? tiposAccesoDao = null)
        {
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _edificioDao = edificioDao ?? throw new ArgumentNullException(nameof(edificioDao));
            _tiposAccesoDao = tiposAccesoDao ?? new TiposAccesoApiDao();

            FiltrarCommand = new RelayCommand(_ =>
            {
                _paginaActual = 1;
                AplicarFiltrosYPaginacion();
            });

            ExportarPdfCommand = new RelayCommand(_ => ExportarReporte("pdf"));
            ExportarExcelCommand = new RelayCommand(_ => ExportarReporte("csv"));

            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaActual > 1)
                {
                    PaginaActual--;
                    AplicarFiltrosYPaginacion();
                }
            });

            PaginaSiguienteCommand = new RelayCommand(_ =>
            {
                if (_paginaActual < _totalPaginas)
                {
                    PaginaActual++;
                    AplicarFiltrosYPaginacion();
                }
            });

            IrPaginaCommand = new RelayCommand(param =>
            {
                if (param != null && int.TryParse(param.ToString(), out int numPagina))
                {
                    if (numPagina >= 1 && numPagina <= _totalPaginas)
                    {
                        PaginaActual = numPagina;
                        AplicarFiltrosYPaginacion();
                    }
                }
            });

            IrUltimaPaginaCommand = new RelayCommand(_ =>
            {
                PaginaActual = Math.Max(1, _totalPaginas);
                AplicarFiltrosYPaginacion();
            });
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();
                var edificiosTask = _edificioDao.ObtenerTodos();
                var tiposAccesoTask = _tiposAccesoDao.ObtenerTodos();

                await Task.WhenAll(registrosTask, personasTask, lectoresTask, areasTask, edificiosTask, tiposAccesoTask);

                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();
                _areasCache = areasTask.Result ?? new List<Area>();
                _edificiosCache = edificiosTask.Result ?? new List<Edificio>();
                var tiposAcceso = tiposAccesoTask.Result ?? new List<TiposAcceso>();

                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);
                var mapaLectores = lectores.ToDictionary(l => l.LectorId, l => l);
                var mapaAreas = _areasCache.ToDictionary(a => a.AreaId, a => a);
                var mapaEdificios = _edificiosCache.ToDictionary(e => e.EdificioId, e => e);
                var mapaTiposAcceso = tiposAcceso.ToDictionary(t => t.TipoRegistroId, t => t.Nombre);

                var mapaUidPorPersona = await IntentarCargarUidsCredencialesAsync();

                ListaEdificios.Clear();
                ListaEdificios.Add("Todos los Edificios");
                foreach (var ed in _edificiosCache.OrderBy(e => e.Nombre))
                    ListaEdificios.Add(ed.Nombre);

                _edificioSeleccionado = "Todos los Edificios";
                OnPropertyChanged(nameof(EdificioSeleccionado));
                ActualizarComboUbicacionesPorEdificio();

                _todosLosRegistros = registros
                    .OrderByDescending(r => r.FechaHora)
                    .Select(r =>
                    {
                        bool esDesconocido = r.PersonaId <= 0 || !mapaPersonas.ContainsKey(r.PersonaId);
                        string nombrePersona = "UID Desconocido";
                        string carnet = "-";
                        string uidTarjeta = $"UID-{r.RegistroAccesoId:X6}";

                        if (!esDesconocido && mapaPersonas.TryGetValue(r.PersonaId, out var per))
                        {
                            nombrePersona = $"{per.Nombre} {per.Apellidos}".Trim();
                            carnet = string.IsNullOrWhiteSpace(per.NumeroCarnet) ? "-" : per.NumeroCarnet;
                            if (mapaUidPorPersona.TryGetValue(per.PersonaId, out var uidReal) && !string.IsNullOrWhiteSpace(uidReal))
                                uidTarjeta = uidReal;
                        }

                        string labUbicacion = $"Lector #{r.LectorId}";
                        string nombreEdificio = "Sin Edificio";
                        string tipoAccesoTexto = "Tarjeta RFID";
                        string tipoRegistro = "Entrada";

                        if (mapaLectores.TryGetValue(r.LectorId, out var lec))
                        {
                            if (!string.IsNullOrWhiteSpace(lec.TipoAcceso))
                                tipoRegistro = lec.TipoAcceso;

                            // Resolver Tipo de Acceso desde la tabla TiposAcceso (por FK en Lector/Registro o coincidencia)
                            int? tipoAccesoId = ObtenerTipoAccesoId(r) ?? ObtenerTipoAccesoId(lec);
                            if (tipoAccesoId.HasValue && mapaTiposAcceso.TryGetValue(tipoAccesoId.Value, out var nombreTipoApi) && !string.IsNullOrWhiteSpace(nombreTipoApi))
                            {
                                tipoAccesoTexto = nombreTipoApi;
                            }
                            else
                            {
                                var coincidencia = tiposAcceso.FirstOrDefault(t =>
                                    !string.IsNullOrWhiteSpace(lec.TipoAcceso) &&
                                    string.Equals(t.Nombre.Trim(), lec.TipoAcceso.Trim(), StringComparison.OrdinalIgnoreCase));

                                if (coincidencia != null)
                                    tipoAccesoTexto = coincidencia.Nombre;
                                else if (tiposAcceso.Count > 0)
                                    tipoAccesoTexto = tiposAcceso.FirstOrDefault(t => t.Estado)?.Nombre ?? tiposAcceso[0].Nombre;
                            }

                            if (mapaAreas.TryGetValue(lec.AreaId, out var area))
                            {
                                labUbicacion = string.IsNullOrWhiteSpace(area.CodigoAula)
                                    ? area.Nombre
                                    : $"{area.Nombre} ({area.CodigoAula})";

                                int edificioId = ObtenerEdificioIdDeArea(area);
                                if (edificioId > 0 && mapaEdificios.TryGetValue(edificioId, out var ed))
                                {
                                    nombreEdificio = ed.Nombre;
                                }
                            }
                        }

                        string motivoNormalizado = NormalizarMotivoRechazo(r.Autorizado, r.MotivoDenegacion);

                        return new HistorialAccesoGridItem
                        {
                            RegistroAccesoId = r.RegistroAccesoId,
                            FechaHora = r.FechaHora,
                            FechaHoraFormateada = r.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                            NombrePersona = nombrePersona,
                            EsDesconocido = esDesconocido,
                            CarnetCodigo = carnet,
                            UidTarjeta = uidTarjeta,
                            NombreEdificio = nombreEdificio,
                            LabUbicacion = labUbicacion,
                            TipoAcceso = tipoAccesoTexto,
                            TipoRegistro = tipoRegistro,
                            EsPermitido = r.Autorizado,
                            MotivoRechazo = r.Autorizado ? "-" : motivoNormalizado
                        };
                    })
                    .ToList();

                AplicarFiltrosYPaginacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar Historial de Accesos: {ex.Message}",
                    "Historial de Accesos", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static int? ObtenerTipoAccesoId(object entidad)
        {
            var t = entidad.GetType();
            var prop = t.GetProperty("TipoRegistroId", BindingFlags.Public | BindingFlags.Instance)
                       ?? t.GetProperty("TipoAccesoId", BindingFlags.Public | BindingFlags.Instance)
                       ?? t.GetProperty("lTRegistro_id", BindingFlags.Public | BindingFlags.Instance);

            if (prop?.GetValue(entidad) is int id && id > 0)
                return id;

            return null;
        }

        private static string NormalizarMotivoRechazo(bool autorizado, string? motivo)
        {
            if (autorizado) return "-";
            if (string.IsNullOrWhiteSpace(motivo)) return "NO PERMITIDO";

            string upper = motivo.Trim().ToUpperInvariant();
            if (upper.Contains("BLOQUEADO")) return "BLOQUEADO";
            if (upper.Contains("SUSPENDIDO")) return "SUSPENDIDO";
            if (upper.Contains("NO PERMITIDO")) return "NO PERMITIDO";

            return motivo.Trim().ToUpperInvariant();
        }

        private void ActualizarComboUbicacionesPorEdificio()
        {
            ListaUbicaciones.Clear();
            ListaUbicaciones.Add("Todas las Ubicaciones");

            IEnumerable<Area> areasFiltradas = _areasCache;
            if (!string.IsNullOrWhiteSpace(EdificioSeleccionado) && EdificioSeleccionado != "Todos los Edificios")
            {
                var edificio = _edificiosCache.FirstOrDefault(e =>
                    string.Equals(e.Nombre, EdificioSeleccionado, StringComparison.OrdinalIgnoreCase));

                if (edificio != null)
                {
                    areasFiltradas = _areasCache.Where(a => ObtenerEdificioIdDeArea(a) == edificio.EdificioId);
                }
            }

            foreach (var area in areasFiltradas.OrderBy(a => a.Nombre))
            {
                string etiqueta = string.IsNullOrWhiteSpace(area.CodigoAula)
                    ? area.Nombre
                    : $"{area.Nombre} ({area.CodigoAula})";
                ListaUbicaciones.Add(etiqueta);
            }

            _ubicacionSeleccionada = "Todas las Ubicaciones";
            OnPropertyChanged(nameof(UbicacionSeleccionada));
        }

        private void AplicarFiltrosYPaginacion()
        {
            DateTime? fechaInicio = null;
            DateTime? fechaFin = null;

            if (!string.IsNullOrWhiteSpace(RangoFechaTexto))
            {
                var partes = RangoFechaTexto.Split(new[] { '-', 'a' }, StringSplitOptions.RemoveEmptyEntries);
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

            string q = TextoBusqueda?.Trim() ?? string.Empty;

            _registrosFiltrados = _todosLosRegistros.Where(r =>
            {
                if (fechaInicio.HasValue && r.FechaHora < fechaInicio.Value) return false;
                if (fechaFin.HasValue && r.FechaHora > fechaFin.Value) return false;

                if (!string.IsNullOrWhiteSpace(EdificioSeleccionado) &&
                    EdificioSeleccionado != "Todos los Edificios" &&
                    !string.Equals(r.NombreEdificio, EdificioSeleccionado, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (!string.IsNullOrWhiteSpace(UbicacionSeleccionada) &&
                    UbicacionSeleccionada != "Todas las Ubicaciones" &&
                    !string.Equals(r.LabUbicacion, UbicacionSeleccionada, StringComparison.OrdinalIgnoreCase))
                    return false;

                if (!string.IsNullOrWhiteSpace(EstadoSeleccionado) && EstadoSeleccionado != "Todos")
                {
                    if (EstadoSeleccionado == "Permitido" && !r.EsPermitido) return false;
                    if (EstadoSeleccionado == "Denegado" && r.EsPermitido) return false;
                }

                if (!string.IsNullOrWhiteSpace(MotivoRechazoSeleccionado) && MotivoRechazoSeleccionado != "Todos")
                {
                    if (r.EsPermitido || !string.Equals(r.MotivoRechazo, MotivoRechazoSeleccionado, StringComparison.OrdinalIgnoreCase))
                        return false;
                }

                if (!string.IsNullOrEmpty(q))
                {
                    bool coincide =
                        r.NombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        r.CarnetCodigo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        r.UidTarjeta.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        r.LabUbicacion.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        r.TipoAcceso.Contains(q, StringComparison.OrdinalIgnoreCase);

                    if (!coincide) return false;
                }

                return true;
            }).ToList();

            TotalPaginas = Math.Max(1, (int)Math.Ceiling((double)_registrosFiltrados.Count / FilasPorPagina));
            if (PaginaActual > TotalPaginas) PaginaActual = TotalPaginas;

            var pagina = _registrosFiltrados
                .Skip((PaginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            HistorialAccesosPaginado.Clear();
            foreach (var item in pagina)
                HistorialAccesosPaginado.Add(item);
        }

        private void ExportarReporte(string formato)
        {
            if (_registrosFiltrados.Count == 0)
            {
                MessageBox.Show("No hay registros filtrados para exportar.",
                    "Exportar Reporte", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                FileName = $"Historial_Accesos_{DateTime.Now:yyyyMMdd_HHmm}",
                Filter = formato == "pdf"
                    ? "Archivo de Reporte (*.html;*.pdf)|*.html|Todos (*.*)|*.*"
                    : "Archivo Excel CSV (*.csv)|*.csv|Todos (*.*)|*.*"
            };

            if (dlg.ShowDialog() != true) return;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("Fecha y Hora;Usuario / Persona;Carnet / Codigo;UID Tarjeta;Lab / Ubicacion;Tipo Acceso;Tipo Registro;Estado;Motivo Rechazo");
                foreach (var r in _registrosFiltrados)
                {
                    sb.AppendLine($"{r.FechaHoraFormateada};{r.NombrePersona};{r.CarnetCodigo};{r.UidTarjeta};{r.LabUbicacion};{r.TipoAcceso};{r.TipoRegistro};{(r.EsPermitido ? "Permitido" : "Denegado")};{r.MotivoRechazo}");
                }

                File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show($"Reporte exportado correctamente ({_registrosFiltrados.Count} registros) en:\n{dlg.FileName}",
                    "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al exportar el archivo: {ex.Message}",
                    "Exportar Reporte", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static int ObtenerEdificioIdDeArea(Area area)
        {
            var prop = area.GetType().GetProperty("EdificioId", BindingFlags.Public | BindingFlags.Instance);
            if (prop != null && prop.GetValue(area) is int id)
                return id;
            return 0;
        }

        private static async Task<Dictionary<int, string>> IntentarCargarUidsCredencialesAsync()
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
                // Si CredencialesApiDao no está disponible, se usa UID generado del registro
            }

            return mapa;
        }
    }

    public sealed class HistorialAccesoGridItem
    {
        public int RegistroAccesoId { get; set; }
        public DateTime FechaHora { get; set; }
        public string FechaHoraFormateada { get; set; } = string.Empty;
        public string NombrePersona { get; set; } = string.Empty;
        public bool EsDesconocido { get; set; }
        public string CarnetCodigo { get; set; } = "-";
        public string UidTarjeta { get; set; } = string.Empty;
        public string NombreEdificio { get; set; } = string.Empty;
        public string LabUbicacion { get; set; } = string.Empty;
        public string TipoAcceso { get; set; } = string.Empty;
        public string TipoRegistro { get; set; } = string.Empty;
        public bool EsPermitido { get; set; }
        public string MotivoRechazo { get; set; } = "-";
    }
}