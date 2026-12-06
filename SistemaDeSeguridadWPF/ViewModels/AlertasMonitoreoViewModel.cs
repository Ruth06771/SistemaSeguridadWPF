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
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class AlertasMonitoreoViewModel : ViewModelBase
    {
        private readonly ICentroAlertasDao _centroAlertasDao;
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IAreaDao _areaDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;

        private List<AlertaMonitoreoGridItem> _todasLasAlertas = new();

        public ObservableCollection<AlertaMonitoreoGridItem> ListaAlertas { get; } = new();

        public ObservableCollection<string> OpcionesFiltroAlerta { get; } =
            new() { "Solo Activas", "Todas las Alertas", "Resueltas" };

        // =========================================================
        // 3 TARJETAS KPI SUPERIORES
        // =========================================================
        private int _alertasActivasCount;
        public int AlertasActivasCount
        {
            get => _alertasActivasCount;
            set => SetProperty(ref _alertasActivasCount, value);
        }

        private string _lectoresEnLineaTexto = "0 / 0";
        public string LectoresEnLineaTexto
        {
            get => _lectoresEnLineaTexto;
            set => SetProperty(ref _lectoresEnLineaTexto, value);
        }

        private string _lectoresOperatividadTexto = "Sincronizando estado de lectores...";
        public string LectoresOperatividadTexto
        {
            get => _lectoresOperatividadTexto;
            set => SetProperty(ref _lectoresOperatividadTexto, value);
        }

        private int _intentosDenegadosHoyCount;
        public int IntentosDenegadosHoyCount
        {
            get => _intentosDenegadosHoyCount;
            set => SetProperty(ref _intentosDenegadosHoyCount, value);
        }

        // =========================================================
        // BÚSQUEDA, FILTRO Y CHIP ACTIVO
        // =========================================================
        private string _textoBusquedaAlerta = string.Empty;
        public string TextoBusquedaAlerta
        {
            get => _textoBusquedaAlerta;
            set
            {
                if (SetProperty(ref _textoBusquedaAlerta, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private string _filtroEstadoAlerta = "Solo Activas";
        public string FiltroEstadoAlerta
        {
            get => _filtroEstadoAlerta;
            set
            {
                if (SetProperty(ref _filtroEstadoAlerta, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private string _chipFiltroTexto = "▼ Filtro Activo: Solo Activas (0)  ✕";
        public string ChipFiltroTexto
        {
            get => _chipFiltroTexto;
            set => SetProperty(ref _chipFiltroTexto, value);
        }

        private bool _mostrarChipFiltro = true;
        public bool MostrarChipFiltro
        {
            get => _mostrarChipFiltro;
            set => SetProperty(ref _mostrarChipFiltro, value);
        }

        // =========================================================
        // PAGINACIÓN Y TOAST
        // =========================================================
        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        public int FilasPorPagina { get; } = 8;

        private string _rangoMostrado = "0-0";
        public string RangoMostrado
        {
            get => _rangoMostrado;
            set => SetProperty(ref _rangoMostrado, value);
        }

        private int _totalAlertas;
        public int TotalAlertas
        {
            get => _totalAlertas;
            set => SetProperty(ref _totalAlertas, value);
        }

        private bool _mostrarToastBitacora = true;
        public bool MostrarToastBitacora
        {
            get => _mostrarToastBitacora;
            set => SetProperty(ref _mostrarToastBitacora, value);
        }

        private string _mensajeToastBitacora = "Sincronizando eventos en tiempo real...";
        public string MensajeToastBitacora
        {
            get => _mensajeToastBitacora;
            set => SetProperty(ref _mensajeToastBitacora, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand VerDetalleAlertaCommand { get; }
        public ICommand LimpiarFiltroChipCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        public AlertasMonitoreoViewModel()
            : this(
                new CentroAlertasApiDao(),
                new RegistroAccesosApiDao(),
                new AreaApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao())
        {
        }

        public AlertasMonitoreoViewModel(
            ICentroAlertasDao centroAlertasDao,
            IRegistroAccesoDao registroAccesoDao,
            IAreaDao areaDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao)
        {
            _centroAlertasDao = centroAlertasDao ?? throw new ArgumentNullException(nameof(centroAlertasDao));
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));

            VerDetalleAlertaCommand = new AsyncRelayCommand(p => InspeccionarAlertaAsync(p as AlertaMonitoreoGridItem));
            LimpiarFiltroChipCommand = new RelayCommand(_ => FiltroEstadoAlerta = "Todas las Alertas");

            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaActual > 1)
                {
                    _paginaActual--;
                    AplicarFiltroYPaginacion();
                }
            });

            PaginaSiguienteCommand = new RelayCommand(_ =>
            {
                if (_paginaActual < _totalPaginas)
                {
                    _paginaActual++;
                    AplicarFiltroYPaginacion();
                }
            });
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var alertasTask = _centroAlertasDao.ObtenerTodos();
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();

                await Task.WhenAll(alertasTask, registrosTask, areasTask, personasTask, lectoresTask);

                var alertas = alertasTask.Result ?? new List<CentroAlertas>();
                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var areas = areasTask.Result ?? new List<Area>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();

                var mapaRegistros = registros.ToDictionary(r => r.RegistroAccesoId, r => r);
                var mapaAreas = areas.ToDictionary(a => a.AreaId, a => a);
                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);

                // 1. KPI Lectores en Línea (sLector_estado = 1)
                int totalLectores = lectores.Count;
                int lectoresActivos = lectores.Count(l => l.Estado);
                int porcentaje = totalLectores > 0
                    ? (int)Math.Round((double)lectoresActivos * 100 / totalLectores)
                    : 0;

                LectoresEnLineaTexto = $"{lectoresActivos} / {totalLectores}";
                LectoresOperatividadTexto = $"{porcentaje}% operatividad (dbo.TblLectores: sLector_estado = 1)";

                // 2. KPI Intentos Denegados Hoy (sRegistro_Autorizado = 0)
                DateTime hoy = DateTime.Today;
                IntentosDenegadosHoyCount = registros.Count(r =>
                    !r.Autorizado && r.FechaHora.Date == hoy);

                // 3. Construir filas cruzando TblCentroAlertas -> TblArea + TblRegistroAccesos -> TblPersonas
                _todasLasAlertas = alertas
                    .OrderByDescending(a => a.FechaHora)
                    .Select(a =>
                    {
                        string nombreArea = $"Área #{a.AreaId}";
                        if (mapaAreas.TryGetValue(a.AreaId, out var area))
                        {
                            nombreArea = string.IsNullOrWhiteSpace(area.CodigoAula)
                                ? area.Nombre
                                : $"{area.Nombre} ({area.CodigoAula})";
                        }

                        string nombrePersona = "Desconocido";
                        string documento = "Sin documento";
                        string motivo = "Acceso Denegado";
                        int lectorId = 0;

                        if (mapaRegistros.TryGetValue(a.RegistroAccesoId, out var reg))
                        {
                            lectorId = reg.LectorId;
                            if (!string.IsNullOrWhiteSpace(reg.MotivoDenegacion))
                                motivo = reg.MotivoDenegacion;

                            if (mapaPersonas.TryGetValue(reg.PersonaId, out var per))
                            {
                                nombrePersona = $"{per.Nombre} {per.Apellidos}".Trim();
                                documento = string.IsNullOrWhiteSpace(per.NumeroCarnet)
                                    ? $"ID Persona: {per.PersonaId}"
                                    : $"CI: {per.NumeroCarnet}";
                            }
                            else
                            {
                                nombrePersona = $"Persona #{reg.PersonaId}";
                            }
                        }

                        string tipoAlerta = ClasificarTipoAlerta(motivo);
                        bool esRecienteActiva = a.FechaHora >= DateTime.Now.AddHours(-24);

                        return new AlertaMonitoreoGridItem
                        {
                            CentroAlertaId = a.CentroAlertaId,
                            AreaId = a.AreaId,
                            RegistroAccesoId = a.RegistroAccesoId,
                            LectorId = lectorId,
                            IdAlertaFormateado = $"ALT-{a.CentroAlertaId:D4}",
                            NombreArea = nombreArea,
                            TipoAlerta = tipoAlerta,
                            NombrePersona = nombrePersona,
                            DocumentoTexto = documento,
                            MotivoDenegacion = motivo,
                            FechaHora = a.FechaHora,
                            FechaHoraTexto = a.FechaHora.ToString("dd/MM/yyyy HH:mm:ss"),
                            EsActiva = esRecienteActiva
                        };
                    })
                    .ToList();

                AlertasActivasCount = _todasLasAlertas.Count(x => x.EsActiva);
                MensajeToastBitacora = $"Mostrando {IntentosDenegadosHoyCount} accesos denegados de hoy";
                MostrarToastBitacora = true;

                AplicarFiltroYPaginacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al sincronizar Alertas y Monitoreo: {ex.Message}",
                    "Alertas y Monitoreo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string ClasificarTipoAlerta(string motivo)
        {
            if (motivo.Contains("Bloqueado", StringComparison.OrdinalIgnoreCase) ||
                motivo.Contains("Lista Negra", StringComparison.OrdinalIgnoreCase))
                return "Bloqueo Perimetral";

            if (motivo.Contains("Suspendido", StringComparison.OrdinalIgnoreCase))
                return "Usuario Suspendido";

            if (motivo.Contains("Horario", StringComparison.OrdinalIgnoreCase))
                return "Fuera de Horario";

            if (motivo.Contains("Tarjeta", StringComparison.OrdinalIgnoreCase) ||
                motivo.Contains("RFID", StringComparison.OrdinalIgnoreCase))
                return "Credencial Inválida";

            return "Acceso Denegado";
        }

        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusquedaAlerta?.Trim() ?? string.Empty;

            var filtradas = _todasLasAlertas.Where(a =>
            {
                bool coincideTexto =
                    string.IsNullOrEmpty(q) ||
                    a.IdAlertaFormateado.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.NombreArea.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.TipoAlerta.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.NombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.DocumentoTexto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.MotivoDenegacion.Contains(q, StringComparison.OrdinalIgnoreCase);

                bool coincideEstado =
                    string.IsNullOrEmpty(FiltroEstadoAlerta) ||
                    FiltroEstadoAlerta == "Todas las Alertas" ||
                    (FiltroEstadoAlerta == "Solo Activas" && a.EsActiva) ||
                    (FiltroEstadoAlerta == "Resueltas" && !a.EsActiva);

                return coincideTexto && coincideEstado;
            }).ToList();

            TotalAlertas = filtradas.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalAlertas / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            if (FiltroEstadoAlerta == "Todas las Alertas")
            {
                MostrarChipFiltro = false;
            }
            else
            {
                MostrarChipFiltro = true;
                ChipFiltroTexto = $"▼ Filtro Activo: {FiltroEstadoAlerta} ({TotalAlertas})  ✕";
            }

            var pagina = filtradas
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            ListaAlertas.Clear();
            foreach (var item in pagina)
                ListaAlertas.Add(item);

            if (TotalAlertas == 0)
            {
                RangoMostrado = "0-0";
            }
            else
            {
                int inicio = ((_paginaActual - 1) * FilasPorPagina) + 1;
                int fin = Math.Min(_paginaActual * FilasPorPagina, TotalAlertas);
                RangoMostrado = $"{inicio}-{fin}";
            }
        }

        private async Task InspeccionarAlertaAsync(AlertaMonitoreoGridItem? item)
        {
            if (item == null) return;

            string detalle =
                $"ID Alerta: {item.IdAlertaFormateado}\n" +
                $"Nombre de Área: {item.NombreArea}\n" +
                $"Tipo de Alerta: {item.TipoAlerta}\n" +
                $"Fecha y Hora: {item.FechaHoraTexto}\n" +
                $"Nombre Persona: {item.NombrePersona} ({item.DocumentoTexto})\n" +
                $"Motivo Detallado: {item.MotivoDenegacion}\n" +
                $"Registro Acceso ID: #{item.RegistroAccesoId}\n\n" +
                $"¿Desea marcar esta alerta como atendida/archivada (eliminarla de alertas activas)?";

            var resp = MessageBox.Show(detalle, "Inspección de Incidencia Perimetral",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (resp == MessageBoxResult.Yes)
            {
                try
                {
                    await _centroAlertasDao.Eliminar(item.CentroAlertaId);
                    await CargarDatosAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo archivar la alerta: {ex.Message}",
                        "Alertas y Monitoreo", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    public sealed class AlertaMonitoreoGridItem
    {
        public int CentroAlertaId { get; set; }
        public int AreaId { get; set; }
        public int RegistroAccesoId { get; set; }
        public int LectorId { get; set; }
        public string IdAlertaFormateado { get; set; } = string.Empty;
        public string NombreArea { get; set; } = string.Empty;
        public string TipoAlerta { get; set; } = string.Empty;
        public string NombrePersona { get; set; } = string.Empty;
        public string DocumentoTexto { get; set; } = string.Empty;
        public string MotivoDenegacion { get; set; } = string.Empty;
        public DateTime FechaHora { get; set; }
        public string FechaHoraTexto { get; set; } = string.Empty;
        public bool EsActiva { get; set; }
    }
}