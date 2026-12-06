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
    public class PasesEspecialesViewModel : ViewModelBase
    {
        private readonly IPasesEspecialesDao _pasesDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;
        private readonly IAreaDao _areaDao;

        private List<PersonaComboOpcion> _todasLasPersonas = new();
        private List<LectorComboOpcion> _todosLosLectores = new();
        private List<PaseEspecialGridItem> _todosLosPases = new();
        private int _paseIdEdicion = 0;
        private bool _actualizandoDesdeSeleccion;

        public ObservableCollection<PersonaComboOpcion> PersonasFiltradas { get; } = new();
        public ObservableCollection<LectorComboOpcion> LectoresFiltrados { get; } = new();
        public ObservableCollection<PaseEspecialGridItem> PasesPaginados { get; } = new();
        public ObservableCollection<PaginaPaseItem> Paginas { get; } = new();

        public ObservableCollection<string> EstadosOpciones { get; } =
            new() { "Activo", "Inactivo" };

        // =========================================================
        // 1. PERSONA AUTORIZADA CON BÚSQUEDA EN TIEMPO REAL
        // =========================================================
        private PersonaComboOpcion? _personaSeleccionada;
        public PersonaComboOpcion? PersonaSeleccionada
        {
            get => _personaSeleccionada;
            set
            {
                if (SetProperty(ref _personaSeleccionada, value) && value != null)
                {
                    _actualizandoDesdeSeleccion = true;
                    TextoFiltroPersona = value.TextoDisplay;
                    _actualizandoDesdeSeleccion = false;
                }
            }
        }

        private string _textoFiltroPersona = string.Empty;
        public string TextoFiltroPersona
        {
            get => _textoFiltroPersona;
            set
            {
                if (SetProperty(ref _textoFiltroPersona, value) && !_actualizandoDesdeSeleccion)
                {
                    FiltrarPersonas(value);
                    IsPersonaDropDownOpen = true;
                }
            }
        }

        private bool _isPersonaDropDownOpen;
        public bool IsPersonaDropDownOpen
        {
            get => _isPersonaDropDownOpen;
            set => SetProperty(ref _isPersonaDropDownOpen, value);
        }

        // =========================================================
        // 2. LECTOR / PUNTO DE ACCESO CON BÚSQUEDA EN TIEMPO REAL
        // =========================================================
        private LectorComboOpcion? _lectorSeleccionado;
        public LectorComboOpcion? LectorSeleccionado
        {
            get => _lectorSeleccionado;
            set
            {
                if (SetProperty(ref _lectorSeleccionado, value) && value != null)
                {
                    _actualizandoDesdeSeleccion = true;
                    TextoFiltroLector = value.TextoDisplay;
                    _actualizandoDesdeSeleccion = false;
                }
            }
        }

        private string _textoFiltroLector = string.Empty;
        public string TextoFiltroLector
        {
            get => _textoFiltroLector;
            set
            {
                if (SetProperty(ref _textoFiltroLector, value) && !_actualizandoDesdeSeleccion)
                {
                    FiltrarLectores(value);
                    IsLectorDropDownOpen = true;
                }
            }
        }

        private bool _isLectorDropDownOpen;
        public bool IsLectorDropDownOpen
        {
            get => _isLectorDropDownOpen;
            set => SetProperty(ref _isLectorDropDownOpen, value);
        }

        // =========================================================
        // RESTO DE CAMPOS DEL FORMULARIO (dbo.TblPasesEspeciales)
        // =========================================================
        private string _motivo = string.Empty;
        public string Motivo
        {
            get => _motivo;
            set => SetProperty(ref _motivo, value);
        }

        private DateTime? _fechaInicio = DateTime.Today;
        public DateTime? FechaInicio
        {
            get => _fechaInicio;
            set => SetProperty(ref _fechaInicio, value);
        }

        private string _horaInicio = "08:00";
        public string HoraInicio
        {
            get => _horaInicio;
            set => SetProperty(ref _horaInicio, value);
        }

        private DateTime? _fechaFin = DateTime.Today.AddDays(1);
        public DateTime? FechaFin
        {
            get => _fechaFin;
            set => SetProperty(ref _fechaFin, value);
        }

        private string _horaFin = "18:00";
        public string HoraFin
        {
            get => _horaFin;
            set => SetProperty(ref _horaFin, value);
        }

        private string _estadoSeleccionado = "Activo";
        public string EstadoSeleccionado
        {
            get => _estadoSeleccionado;
            set => SetProperty(ref _estadoSeleccionado, value);
        }

        public string TextoBotonGuardar =>
            _paseIdEdicion == 0 ? "Guardar Pase" : "Actualizar Pase";

        // =========================================================
        // BÚSQUEDA EN TABLA, FILTRO DE ESTADO Y PAGINACIÓN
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
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private bool _filtroTodos = true;
        public bool FiltroTodos
        {
            get => _filtroTodos;
            set
            {
                if (SetProperty(ref _filtroTodos, value) && value)
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private bool _filtroActivos;
        public bool FiltroActivos
        {
            get => _filtroActivos;
            set
            {
                if (SetProperty(ref _filtroActivos, value) && value)
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private bool _filtroInactivos;
        public bool FiltroInactivos
        {
            get => _filtroInactivos;
            set
            {
                if (SetProperty(ref _filtroInactivos, value) && value)
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        public int FilasPorPagina { get; } = 6;

        private int _totalRegistros;
        public int TotalRegistros
        {
            get => _totalRegistros;
            set => SetProperty(ref _totalRegistros, value);
        }

        private int _pasesActivosCount;
        public int PasesActivosCount
        {
            get => _pasesActivosCount;
            set => SetProperty(ref _pasesActivosCount, value);
        }

        private string _rangoMostrado = "0-0";
        public string RangoMostrado
        {
            get => _rangoMostrado;
            set => SetProperty(ref _rangoMostrado, value);
        }

        private string _estadoServicio = "Conectando con servidor...";
        public string EstadoServicio
        {
            get => _estadoServicio;
            set => SetProperty(ref _estadoServicio, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarPaseCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand EditarPaseCommand { get; }
        public ICommand ToggleEstadoPaseCommand { get; }
        public ICommand EliminarPaseCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }
        public ICommand IrPaginaCommand { get; }

        public PasesEspecialesViewModel(
            IPasesEspecialesDao pasesDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao,
            IAreaDao areaDao)
        {
            _pasesDao = pasesDao ?? throw new ArgumentNullException(nameof(pasesDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));

            GuardarPaseCommand = new AsyncRelayCommand(_ => GuardarPaseAsync());
            CancelarCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarPaseCommand = new RelayCommand(p => CargarParaEdicion(p as PaseEspecialGridItem));
            ToggleEstadoPaseCommand = new AsyncRelayCommand(p => AlternarEstadoAsync(p as PaseEspecialGridItem));
            EliminarPaseCommand = new AsyncRelayCommand(p => EliminarPaseAsync(p as PaseEspecialGridItem));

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

            IrPaginaCommand = new RelayCommand(p =>
            {
                if (p != null && int.TryParse(p.ToString(), out int num) && num >= 1 && num <= _totalPaginas)
                {
                    _paginaActual = num;
                    AplicarFiltroYPaginacion();
                }
            });

            _ = CargarTodoAsync();
        }

        // =========================================================
        // FILTRADO DE PERSONAS Y LECTORES EN LOS COMBOBOX
        // =========================================================
        private void FiltrarPersonas(string filtro)
        {
            string q = filtro?.Trim() ?? string.Empty;

            var coincidencias = string.IsNullOrEmpty(q)
                ? _todasLasPersonas
                : _todasLasPersonas.Where(p =>
                    p.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.Documento.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.TipoPersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.TextoDisplay.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            PersonasFiltradas.Clear();
            foreach (var p in coincidencias)
                PersonasFiltradas.Add(p);

            if (_personaSeleccionada != null && !coincidencias.Any(x => x.PersonaId == _personaSeleccionada.PersonaId))
            {
                _personaSeleccionada = null;
                OnPropertyChanged(nameof(PersonaSeleccionada));
            }
        }

        private void FiltrarLectores(string filtro)
        {
            string q = filtro?.Trim() ?? string.Empty;

            var coincidencias = string.IsNullOrEmpty(q)
                ? _todosLosLectores
                : _todosLosLectores.Where(l =>
                    l.Codigo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    l.Ubicacion.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    l.TextoDisplay.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            LectoresFiltrados.Clear();
            foreach (var l in coincidencias)
                LectoresFiltrados.Add(l);

            if (_lectorSeleccionado != null && !coincidencias.Any(x => x.LectorId == _lectorSeleccionado.LectorId))
            {
                _lectorSeleccionado = null;
                OnPropertyChanged(nameof(LectorSeleccionado));
            }
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarTodoAsync()
        {
            try
            {
                EstadoServicio = "Sincronizando con dbo.TblPasesEspeciales...";

                var pasesTask = _pasesDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();

                await Task.WhenAll(pasesTask, personasTask, lectoresTask, areasTask);

                var pases = pasesTask.Result ?? new List<PasesEspeciales>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();
                var areas = areasTask.Result ?? new List<Area>();

                // 1. Personas
                int personaPreviaId = PersonaSeleccionada?.PersonaId ?? 0;
                _todasLasPersonas = personas
                    .OrderBy(x => x.Nombre)
                    .Select(p =>
                    {
                        string nombreCompleto = $"{p.Nombre} {p.Apellidos}".Trim();
                        string display = string.IsNullOrWhiteSpace(p.NumeroCarnet)
                            ? $"{nombreCompleto} ({p.TipoPersona})"
                            : $"{nombreCompleto} • CI: {p.NumeroCarnet}";
                        return new PersonaComboOpcion(p.PersonaId, nombreCompleto, p.NumeroCarnet ?? string.Empty, p.TipoPersona ?? string.Empty, display);
                    })
                    .ToList();

                FiltrarPersonas(string.Empty);
                if (PersonasFiltradas.Count > 0)
                    PersonaSeleccionada = PersonasFiltradas.FirstOrDefault(x => x.PersonaId == personaPreviaId) ?? PersonasFiltradas[0];

                // 2. Lectores
                int lectorPrevioId = LectorSeleccionado?.LectorId ?? 0;
                _todosLosLectores = lectores
                    .OrderBy(x => x.LectorId)
                    .Select(l =>
                    {
                        var area = areas.FirstOrDefault(a => a.AreaId == l.AreaId);
                        string ubicacion = area != null ? $"{area.Nombre} ({area.CodigoAula})" : $"Área #{l.AreaId}";
                        string display = $"{l.Codigo} • {ubicacion}";
                        return new LectorComboOpcion(l.LectorId, l.Codigo ?? string.Empty, ubicacion, display);
                    })
                    .ToList();

                FiltrarLectores(string.Empty);
                if (LectoresFiltrados.Count > 0)
                    LectorSeleccionado = LectoresFiltrados.FirstOrDefault(x => x.LectorId == lectorPrevioId) ?? LectoresFiltrados[0];

                // 3. Lista del DataGrid
                _todosLosPases = pases
                    .OrderBy(p => p.PaseEspecialId)
                    .Select(p =>
                    {
                        var per = _todasLasPersonas.FirstOrDefault(x => x.PersonaId == p.PersonaId);
                        var lec = _todosLosLectores.FirstOrDefault(x => x.LectorId == p.LectorId);

                        return new PaseEspecialGridItem
                        {
                            PaseEspecialId = p.PaseEspecialId,
                            PersonaId = p.PersonaId,
                            LectorId = p.LectorId,
                            PersonaNombre = per?.NombreCompleto ?? $"Persona #{p.PersonaId}",
                            PersonaDetalle = per != null ? $"{per.TipoPersona} • CI: {per.Documento}" : "-",
                            LectorCodigo = lec?.Codigo ?? $"Lector #{p.LectorId}",
                            LectorUbicacion = lec?.Ubicacion ?? "-",
                            Motivo = p.Motivo,
                            FechaInicio = p.FechaInicio,
                            FechaFin = p.FechaFin,
                            Estado = p.Estado
                        };
                    })
                    .ToList();

                PasesActivosCount = _todosLosPases.Count(x => x.Estado);
                AplicarFiltroYPaginacion();
                EstadoServicio = $"En línea / Sincronizado ({_todosLosPases.Count} pases especiales)";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"Error API Pases Especiales: {ex.Message}";
            }
        }

        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusqueda?.Trim() ?? string.Empty;

            var filtrados = _todosLosPases.Where(p =>
            {
                bool coincideTexto =
                    string.IsNullOrEmpty(q) ||
                    p.PersonaNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.LectorCodigo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.LectorUbicacion.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.Motivo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.PaseEspecialId.ToString().Contains(q);

                bool coincideEstado =
                    FiltroTodos ||
                    (FiltroActivos && p.Estado) ||
                    (FiltroInactivos && !p.Estado);

                return coincideTexto && coincideEstado;
            }).ToList();

            TotalRegistros = filtrados.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalRegistros / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            var pagina = filtrados
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            PasesPaginados.Clear();
            foreach (var item in pagina)
                PasesPaginados.Add(item);

            if (TotalRegistros == 0)
            {
                RangoMostrado = "0-0";
            }
            else
            {
                int inicio = ((_paginaActual - 1) * FilasPorPagina) + 1;
                int fin = Math.Min(_paginaActual * FilasPorPagina, TotalRegistros);
                RangoMostrado = $"{inicio}-{fin}";
            }

            Paginas.Clear();
            for (int i = 1; i <= _totalPaginas; i++)
                Paginas.Add(new PaginaPaseItem(i, i == _paginaActual));
        }

        // =========================================================
        // OPERACIONES CRUD (DateTimeKind.Unspecified para PostgreSQL)
        // =========================================================
        private async Task GuardarPaseAsync()
        {
            try
            {
                if (PersonaSeleccionada == null && PersonasFiltradas.Count == 1)
                    PersonaSeleccionada = PersonasFiltradas[0];

                if (LectorSeleccionado == null && LectoresFiltrados.Count == 1)
                    LectorSeleccionado = LectoresFiltrados[0];

                if (PersonaSeleccionada == null)
                {
                    EstadoServicio = "Seleccione una persona válida de la lista.";
                    return;
                }

                if (LectorSeleccionado == null)
                {
                    EstadoServicio = "Seleccione un lector válido de la lista.";
                    return;
                }

                if (string.IsNullOrWhiteSpace(Motivo))
                {
                    EstadoServicio = "Ingrese el motivo del pase especial.";
                    return;
                }

                if (FechaInicio == null || FechaFin == null)
                {
                    EstadoServicio = "Seleccione las fechas de inicio y fin.";
                    return;
                }

                if (!TimeOnly.TryParse(HoraInicio.Trim(), out TimeOnly hIni) ||
                    !TimeOnly.TryParse(HoraFin.Trim(), out TimeOnly hFin))
                {
                    EstadoServicio = "Ingrese horas válidas en formato HH:mm (ej. 08:00).";
                    return;
                }

                DateTime dtInicioLocal = FechaInicio.Value.Date.Add(hIni.ToTimeSpan());
                DateTime dtFinLocal = FechaFin.Value.Date.Add(hFin.ToTimeSpan());

                if (dtFinLocal <= dtInicioLocal)
                {
                    EstadoServicio = "La fecha/hora de fin debe ser posterior a la de inicio.";
                    return;
                }

                DateTime dtInicio = DateTime.SpecifyKind(dtInicioLocal, DateTimeKind.Unspecified);
                DateTime dtFin = DateTime.SpecifyKind(dtFinLocal, DateTimeKind.Unspecified);
                bool activo = EstadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase);

                var entidad = new PasesEspeciales(
                    _paseIdEdicion,
                    PersonaSeleccionada.PersonaId,
                    LectorSeleccionado.LectorId,
                    Motivo.Trim(),
                    dtInicio,
                    dtFin,
                    activo);

                if (_paseIdEdicion == 0)
                    await _pasesDao.Crear(entidad);
                else
                    await _pasesDao.Actualizar(entidad);

                LimpiarFormulario();
                await CargarTodoAsync();
                EstadoServicio = "Pase especial guardado correctamente en dbo.TblPasesEspeciales.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"Error al guardar pase especial: {ex.Message}";
            }
        }

        private void CargarParaEdicion(PaseEspecialGridItem? item)
        {
            if (item == null) return;

            _paseIdEdicion = item.PaseEspecialId;

            FiltrarPersonas(string.Empty);
            PersonaSeleccionada = PersonasFiltradas.FirstOrDefault(p => p.PersonaId == item.PersonaId);

            FiltrarLectores(string.Empty);
            LectorSeleccionado = LectoresFiltrados.FirstOrDefault(l => l.LectorId == item.LectorId);

            Motivo = item.Motivo;
            FechaInicio = item.FechaInicio.Date;
            HoraInicio = item.FechaInicio.ToString("HH:mm");
            FechaFin = item.FechaFin.Date;
            HoraFin = item.FechaFin.ToString("HH:mm");
            EstadoSeleccionado = item.Estado ? "Activo" : "Inactivo";

            OnPropertyChanged(nameof(TextoBotonGuardar));
            EstadoServicio = $"Editando pase especial #{item.PaseEspecialId}...";
        }

        private async Task AlternarEstadoAsync(PaseEspecialGridItem? item)
        {
            if (item == null) return;
            try
            {
                var actualizado = new PasesEspeciales(
                    item.PaseEspecialId,
                    item.PersonaId,
                    item.LectorId,
                    item.Motivo,
                    DateTime.SpecifyKind(item.FechaInicio, DateTimeKind.Unspecified),
                    DateTime.SpecifyKind(item.FechaFin, DateTimeKind.Unspecified),
                    !item.Estado);

                await _pasesDao.Actualizar(actualizado);
                await CargarTodoAsync();
                EstadoServicio = $"Estado del pase #{item.PaseEspecialId} actualizado.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"Error al cambiar estado: {ex.Message}";
            }
        }

        private async Task EliminarPaseAsync(PaseEspecialGridItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Eliminar el pase especial #{item.PaseEspecialId} de '{item.PersonaNombre}'?",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _pasesDao.Eliminar(item.PaseEspecialId);
                if (_paseIdEdicion == item.PaseEspecialId)
                    LimpiarFormulario();

                await CargarTodoAsync();
                EstadoServicio = $"Pase especial #{item.PaseEspecialId} eliminado.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"No se pudo eliminar: {ex.Message}";
            }
        }

        private void LimpiarFormulario()
        {
            _paseIdEdicion = 0;
            FiltrarPersonas(string.Empty);
            if (PersonasFiltradas.Count > 0)
                PersonaSeleccionada = PersonasFiltradas[0];

            FiltrarLectores(string.Empty);
            if (LectoresFiltrados.Count > 0)
                LectorSeleccionado = LectoresFiltrados[0];

            Motivo = string.Empty;
            FechaInicio = DateTime.Today;
            HoraInicio = "08:00";
            FechaFin = DateTime.Today.AddDays(1);
            HoraFin = "18:00";
            EstadoSeleccionado = "Activo";
            OnPropertyChanged(nameof(TextoBotonGuardar));
        }
    }

    // =========================================================
    // MODELOS AUXILIARES DE VISTA
    // =========================================================
    public sealed record PersonaComboOpcion(
        int PersonaId,
        string NombreCompleto,
        string Documento,
        string TipoPersona,
        string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }

    public sealed record LectorComboOpcion(
        int LectorId,
        string Codigo,
        string Ubicacion,
        string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }

    public sealed record PaginaPaseItem(int Numero, bool EsActual);

    public sealed class PaseEspecialGridItem
    {
        public int PaseEspecialId { get; set; }
        public int PersonaId { get; set; }
        public int LectorId { get; set; }
        public string PersonaNombre { get; set; } = string.Empty;
        public string PersonaDetalle { get; set; } = string.Empty;
        public string LectorCodigo { get; set; } = string.Empty;
        public string LectorUbicacion { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public bool Estado { get; set; }

        public string VigenciaTexto =>
            $"{FechaInicio:dd/MM/yy HH:mm}  →  {FechaFin:dd/MM/yy HH:mm}";
    }
}