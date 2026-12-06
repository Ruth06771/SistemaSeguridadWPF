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
    public class HorariosViewModel : ViewModelBase
    {
        private readonly IHorarioDao _horarioDao;
        private readonly IDetalleHorarioDao _detalleDao;
        private readonly IAreaDao _areaDao;
        private readonly IGrupoDao _grupoDao;
        private readonly IAcademicoDao _academicoDao;
        private readonly IMateriaDao _materiaDao;

        private List<Area> _areasCache = new();
        private List<Horario> _horariosCache = new();
        private List<HorarioGridItem> _todosLosDetalles = new();

        private int _detalleIdEdicion = 0;

        public ObservableCollection<AreaComboOpcion> Areas { get; } = new();
        public ObservableCollection<GrupoComboOpcion> Grupos { get; } = new();
        public ObservableCollection<HorarioGridItem> HorariosFiltrados { get; } = new();
        public ObservableCollection<DiaBotonItem> DiasSemana { get; } = new();

        public ObservableCollection<string> DiasFiltroOpciones { get; } =
            new() { "Todos los días", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado" };

        // =========================================================
        // 1. CONFIGURACIÓN DE CABECERA (dbo.TblHorario)
        // =========================================================
        private AreaComboOpcion? _areaSeleccionada;
        public AreaComboOpcion? AreaSeleccionada
        {
            get => _areaSeleccionada;
            set => SetProperty(ref _areaSeleccionada, value);
        }

        private DateTime? _fechaInicio = new DateTime(DateTime.Now.Year, 8, 1);
        public DateTime? FechaInicio
        {
            get => _fechaInicio;
            set => SetProperty(ref _fechaInicio, value);
        }

        private DateTime? _fechaFin = new DateTime(DateTime.Now.Year, 12, 20);
        public DateTime? FechaFin
        {
            get => _fechaFin;
            set => SetProperty(ref _fechaFin, value);
        }

        // =========================================================
        // 2. DÍAS Y BLOQUES DE TIEMPO (dbo.TblDetalleHorario)
        // =========================================================
        private GrupoComboOpcion? _grupoSeleccionado;
        public GrupoComboOpcion? GrupoSeleccionado
        {
            get => _grupoSeleccionado;
            set => SetProperty(ref _grupoSeleccionado, value);
        }

        private string _diaSeleccionado = "Lunes";
        public string DiaSeleccionado
        {
            get => _diaSeleccionado;
            set
            {
                if (SetProperty(ref _diaSeleccionado, value))
                    ActualizarEstadoBotonesDia();
            }
        }

        private string _horaInicio = "08:00";
        public string HoraInicio
        {
            get => _horaInicio;
            set => SetProperty(ref _horaInicio, value);
        }

        private string _horaFin = "10:00";
        public string HoraFin
        {
            get => _horaFin;
            set => SetProperty(ref _horaFin, value);
        }

        public string TextoBotonGuardar =>
            _detalleIdEdicion == 0 ? "＋  Agregar Detalle" : "✓  Actualizar Detalle";

        // =========================================================
        // BÚSQUEDA, FILTRO Y CONTADORES
        // =========================================================
        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                    AplicarFiltros();
            }
        }

        private string _diaFiltroSeleccionado = "Todos los días";
        public string DiaFiltroSeleccionado
        {
            get => _diaFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _diaFiltroSeleccionado, value))
                    AplicarFiltros();
            }
        }

        private int _totalRegistros;
        public int TotalRegistros
        {
            get => _totalRegistros;
            set => SetProperty(ref _totalRegistros, value);
        }

        private string _textoResumen = "Sincronizando con servidor...";
        public string TextoResumen
        {
            get => _textoResumen;
            set => SetProperty(ref _textoResumen, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand SeleccionarDiaCommand { get; }
        public ICommand GuardarDetalleCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand EditarDetalleCommand { get; }
        public ICommand EliminarDetalleCommand { get; }

        public HorariosViewModel(
            IHorarioDao horarioDao,
            IDetalleHorarioDao detalleDao,
            IAreaDao areaDao,
            IGrupoDao grupoDao,
            IAcademicoDao academicoDao,
            IMateriaDao materiaDao)
        {
            _horarioDao = horarioDao ?? throw new ArgumentNullException(nameof(horarioDao));
            _detalleDao = detalleDao ?? throw new ArgumentNullException(nameof(detalleDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _grupoDao = grupoDao ?? throw new ArgumentNullException(nameof(grupoDao));
            _academicoDao = academicoDao ?? throw new ArgumentNullException(nameof(academicoDao));
            _materiaDao = materiaDao ?? throw new ArgumentNullException(nameof(materiaDao));

            DiasSemana.Add(new DiaBotonItem("L", "Lunes", true));
            DiasSemana.Add(new DiaBotonItem("M", "Martes", false));
            DiasSemana.Add(new DiaBotonItem("X", "Miércoles", false));
            DiasSemana.Add(new DiaBotonItem("J", "Jueves", false));
            DiasSemana.Add(new DiaBotonItem("V", "Viernes", false));
            DiasSemana.Add(new DiaBotonItem("S", "Sábado", false));

            SeleccionarDiaCommand = new RelayCommand(p =>
            {
                if (p is string dia)
                    DiaSeleccionado = dia;
            });

            GuardarDetalleCommand = new AsyncRelayCommand(_ => GuardarDetalleAsync());
            CancelarCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarDetalleCommand = new RelayCommand(p => CargarParaEdicion(p as HorarioGridItem));
            EliminarDetalleCommand = new AsyncRelayCommand(p => EliminarDetalleAsync(p as HorarioGridItem));

            _ = CargarTodoAsync();
        }

        private void ActualizarEstadoBotonesDia()
        {
            var lista = DiasSemana
                .Select(d => d with { EsSeleccionado = d.NombreCompleto.Equals(DiaSeleccionado, StringComparison.OrdinalIgnoreCase) })
                .ToList();

            DiasSemana.Clear();
            foreach (var d in lista)
                DiasSemana.Add(d);
        }

        // =========================================================
        // CARGA DESDE LA API REAL
        // =========================================================
        public async Task CargarTodoAsync()
        {
            try
            {
                TextoResumen = "Cargando datos desde PostgreSQL...";

                var areasTask = _areaDao.ObtenerTodos();
                var gruposTask = _grupoDao.ObtenerTodos();
                var academicosTask = _academicoDao.ObtenerTodos();
                var materiasTask = _materiaDao.ObtenerTodos();
                var horariosTask = _horarioDao.ObtenerTodos();
                var detallesTask = _detalleDao.ObtenerTodos();

                await Task.WhenAll(areasTask, gruposTask, academicosTask, materiasTask, horariosTask, detallesTask);

                _areasCache = areasTask.Result ?? new List<Area>();
                var grupos = gruposTask.Result ?? new List<Grupo>();
                var academicos = academicosTask.Result ?? new List<Academico>();
                var materias = materiasTask.Result ?? new List<Materia>();
                _horariosCache = horariosTask.Result ?? new List<Horario>();
                var detalles = detallesTask.Result ?? new List<DetalleHorario>();

                // 1. Áreas / Laboratorios
                int areaPreviaId = AreaSeleccionada?.AreaId ?? 0;
                Areas.Clear();
                foreach (var a in _areasCache)
                {
                    Areas.Add(new AreaComboOpcion(
                        a.AreaId,
                        a.Nombre,
                        a.CodigoAula,
                        $"{a.Nombre} ({a.CodigoAula}) - Cap: {a.CapacidadMaxima}"));
                }
                if (Areas.Count > 0)
                    AreaSeleccionada = Areas.FirstOrDefault(x => x.AreaId == areaPreviaId) ?? Areas[0];

                // 2. Grupos / Asignaturas
                int grupoPrevioId = GrupoSeleccionado?.GrupoId ?? 0;
                Grupos.Clear();
                foreach (var g in grupos)
                {
                    var acad = academicos.FirstOrDefault(ac => ac.GrupoId == g.GrupoId);
                    var mat = acad != null ? materias.FirstOrDefault(m => m.MateriaId == acad.MateriaId) : null;

                    string grupoCorto = acad != null && !string.IsNullOrWhiteSpace(acad.NombreGrupo)
                        ? acad.NombreGrupo
                        : $"Grupo #{g.GrupoId}";

                    string materiaNombre = mat != null
                        ? $"{mat.Nombre} ({mat.Codigo})"
                        : g.Descripcion;

                    string display = mat != null
                        ? $"{grupoCorto} • {mat.Nombre}"
                        : $"#{g.GrupoId} • {g.Descripcion}";

                    Grupos.Add(new GrupoComboOpcion(g.GrupoId, grupoCorto, materiaNombre, display));
                }
                if (Grupos.Count > 0)
                    GrupoSeleccionado = Grupos.FirstOrDefault(x => x.GrupoId == grupoPrevioId) ?? Grupos[0];

                // 3. Filas de Horarios Registrados
                _todosLosDetalles = detalles
                    .OrderBy(d => d.DetalleHorarioId)
                    .Select(det =>
                    {
                        var hor = _horariosCache.FirstOrDefault(h => h.HorarioId == det.HorarioId);
                        var area = hor != null ? _areasCache.FirstOrDefault(a => a.AreaId == hor.AreaId) : null;
                        var grp = Grupos.FirstOrDefault(g => g.GrupoId == det.GrupoId);

                        return new HorarioGridItem
                        {
                            DetalleHorarioId = det.DetalleHorarioId,
                            HorarioId = det.HorarioId,
                            AreaId = hor?.AreaId ?? 0,
                            GrupoId = det.GrupoId,
                            Dia = det.Dia,
                            AulaNombre = area?.Nombre ?? $"Área #{hor?.AreaId}",
                            AulaCodigo = area?.CodigoAula ?? "-",
                            MateriaNombre = grp?.MateriaNombre ?? $"Grupo #{det.GrupoId}",
                            GrupoTexto = grp?.GrupoCorto ?? $"G#{det.GrupoId}",
                            FechaInicio = hor?.FechaInicio ?? DateTime.Today,
                            FechaFin = hor?.FechaFin ?? DateTime.Today,
                            HoraInicio = det.HoraInicio.ToString(@"HH\:mm"),
                            HoraFin = det.HoraFin.ToString(@"HH\:mm")
                        };
                    })
                    .ToList();

                AplicarFiltros();
            }
            catch (Exception ex)
            {
                TextoResumen = $"Error al sincronizar: {ex.Message}";
            }
        }

        private void AplicarFiltros()
        {
            string q = TextoBusqueda?.Trim() ?? string.Empty;

            var filtrados = _todosLosDetalles.Where(h =>
            {
                bool coincideBusqueda =
                    string.IsNullOrEmpty(q) ||
                    h.AulaNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    h.AulaCodigo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    h.MateriaNombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    h.GrupoTexto.Contains(q, StringComparison.OrdinalIgnoreCase);

                bool coincideDia =
                    DiaFiltroSeleccionado == "Todos los días" ||
                    h.Dia.Equals(DiaFiltroSeleccionado, StringComparison.OrdinalIgnoreCase);

                return coincideBusqueda && coincideDia;
            }).ToList();

            HorariosFiltrados.Clear();
            foreach (var item in filtrados)
                HorariosFiltrados.Add(item);

            TotalRegistros = _todosLosDetalles.Count;
            TextoResumen = $"Mostrando {HorariosFiltrados.Count} de {TotalRegistros} bloques horarios registrados";
        }

        // =========================================================
        // GUARDAR / ACTUALIZAR / ELIMINAR
        // =========================================================
        private async Task GuardarDetalleAsync()
        {
            try
            {
                if (AreaSeleccionada == null)
                {
                    MessageBox.Show("Seleccione un Laboratorio / Aula.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (GrupoSeleccionado == null)
                {
                    MessageBox.Show("Seleccione un Grupo / Asignatura.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (FechaInicio == null || FechaFin == null || FechaFin.Value.Date < FechaInicio.Value.Date)
                {
                    MessageBox.Show("Verifique las fechas de inicio y fin.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!TimeOnly.TryParse(HoraInicio.Trim(), out TimeOnly tInicio) ||
                    !TimeOnly.TryParse(HoraFin.Trim(), out TimeOnly tFin) ||
                    tFin <= tInicio)
                {
                    MessageBox.Show("Ingrese un rango horario válido en formato HH:mm (ej. 08:00 a 10:00).", "Horario inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                DateTime fIni = DateTime.SpecifyKind(FechaInicio.Value.Date, DateTimeKind.Utc);
                DateTime fFin = DateTime.SpecifyKind(FechaFin.Value.Date, DateTimeKind.Utc);

                TextoResumen = "Guardando en dbo.TblHorario y dbo.TblDetalleHorario...";

                // 1. Buscar o crear cabecera TblHorario
                var cabeceraExistente = _horariosCache.FirstOrDefault(h =>
                    h.AreaId == AreaSeleccionada.AreaId &&
                    h.FechaInicio.Date == fIni.Date &&
                    h.FechaFin.Date == fFin.Date);

                int horarioId;
                if (cabeceraExistente != null)
                {
                    horarioId = cabeceraExistente.HorarioId;
                }
                else
                {
                    await _horarioDao.Crear(new Horario(0, AreaSeleccionada.AreaId, fIni, fFin));
                    var listaHorarios = await _horarioDao.ObtenerTodos() ?? new List<Horario>();
                    var creada = listaHorarios
                        .Where(h => h.AreaId == AreaSeleccionada.AreaId && h.FechaInicio.Date == fIni.Date && h.FechaFin.Date == fFin.Date)
                        .OrderByDescending(h => h.HorarioId)
                        .FirstOrDefault()
                        ?? throw new Exception("No se pudo recuperar el ID de cabecera creado en dbo.TblHorario.");

                    horarioId = creada.HorarioId;
                }

                // 2. Crear o actualizar TblDetalleHorario
                var entidadDetalle = new DetalleHorario(
                    _detalleIdEdicion,
                    horarioId,
                    GrupoSeleccionado.GrupoId,
                    DiaSeleccionado,
                    tInicio,
                    tFin);

                if (_detalleIdEdicion == 0)
                    await _detalleDao.Crear(entidadDetalle);
                else
                    await _detalleDao.Actualizar(entidadDetalle);

                LimpiarFormulario();
                await CargarTodoAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el horario:\n{ex.Message}", "Error API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarParaEdicion(HorarioGridItem? item)
        {
            if (item == null) return;

            _detalleIdEdicion = item.DetalleHorarioId;
            DiaSeleccionado = item.Dia;
            AreaSeleccionada = Areas.FirstOrDefault(a => a.AreaId == item.AreaId);
            GrupoSeleccionado = Grupos.FirstOrDefault(g => g.GrupoId == item.GrupoId);
            FechaInicio = item.FechaInicio;
            FechaFin = item.FechaFin;
            HoraInicio = item.HoraInicio;
            HoraFin = item.HoraFin;

            OnPropertyChanged(nameof(TextoBotonGuardar));
        }

        private async Task EliminarDetalleAsync(HorarioGridItem? item)
        {
            if (item == null) return;

            if (MessageBox.Show($"¿Eliminar el bloque horario #{item.DetalleHorarioId} ({item.Dia} {item.HorarioTexto})?",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _detalleDao.Eliminar(item.DetalleHorarioId);
                if (_detalleIdEdicion == item.DetalleHorarioId)
                    LimpiarFormulario();

                await CargarTodoAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar bloque horario:\n{ex.Message}", "Error API", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _detalleIdEdicion = 0;
            DiaSeleccionado = "Lunes";
            HoraInicio = "08:00";
            HoraFin = "10:00";
            OnPropertyChanged(nameof(TextoBotonGuardar));
        }
    }

    // =========================================================
    // MODELOS AUXILIARES DE VISTA
    // =========================================================
    public sealed record DiaBotonItem(string Letra, string NombreCompleto, bool EsSeleccionado);

    public sealed record AreaComboOpcion(int AreaId, string Nombre, string CodigoAula, string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }

    public sealed record GrupoComboOpcion(int GrupoId, string GrupoCorto, string MateriaNombre, string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }

    public sealed class HorarioGridItem
    {
        public int DetalleHorarioId { get; set; }
        public int HorarioId { get; set; }
        public int AreaId { get; set; }
        public int GrupoId { get; set; }
        public string Dia { get; set; } = string.Empty;
        public string AulaNombre { get; set; } = string.Empty;
        public string AulaCodigo { get; set; } = string.Empty;
        public string MateriaNombre { get; set; } = string.Empty;
        public string GrupoTexto { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string HoraInicio { get; set; } = string.Empty;
        public string HoraFin { get; set; } = string.Empty;

        public string HorarioTexto => $"{HoraInicio} - {HoraFin}";
        public string VigenciaTexto => $"{FechaInicio:dd/MM/yy} - {FechaFin:dd/MM/yy}";

        public string DiaCorto => Dia switch
        {
            "Lunes" => "Lun",
            "Martes" => "Mar",
            "Miércoles" => "Mié",
            "Jueves" => "Jue",
            "Viernes" => "Vie",
            "Sábado" => "Sáb",
            _ => Dia
        };
    }
}