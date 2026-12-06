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
    public class GruposViewModel : ViewModelBase
    {
        private readonly IGrupoDao _grupoDao;
        private readonly IGrupoDetalleDao _grupoDetalleDao;
        private readonly IAcademicoDao _academicoDao;
        private readonly IExternoDao _externoDao;
        private readonly IMateriaDao _materiaDao;
        private readonly IPersonasDao _personasDao;

        private List<GrupoDetalle> _detallesCache = new();
        private List<Academico> _academicosCache = new();
        private List<Externo> _externosCache = new();
        private List<Materia> _materiasCache = new();
        private List<Persona> _personasCache = new();

        private int _grupoIdEdicion = 0;
        private int _grupoDetalleIdEdicion = 0;
        private bool _esEdicionAcademico = false;
        private bool _esEdicionExterno = false;

        // =========================================================
        // COLECCIONES DE LAS 4 TABLAS Y COMBOS
        // =========================================================
        public ObservableCollection<GrupoRowItem> Grupos { get; } = new();
        public ObservableCollection<GrupoDetalleRowItem> GruposDetalle { get; } = new();
        public ObservableCollection<AcademicoRowItem> Academicos { get; } = new();
        public ObservableCollection<ExternoRowItem> Externos { get; } = new();

        public ObservableCollection<GrupoComboItem> GruposCombo { get; } = new();
        public ObservableCollection<PersonaComboItem> PersonasCombo { get; } = new();
        public ObservableCollection<MateriaComboItem> MateriasCombo { get; } = new();

        public ObservableCollection<string> TiposGrupoOpciones { get; } =
            new() { "Académico", "Externo" };

        public ObservableCollection<string> EstadosActivosOpciones { get; } =
            new() { "Activo", "Inactivo" };

        public ObservableCollection<string> EstadosDetalleOpciones { get; } =
            new() { "Habilitado", "Suspendido" };

        public ObservableCollection<string> RolesDetalleOpciones { get; } =
            new() { "Estudiante", "Docente", "Auxiliar", "Invitado", "Coordinador" };

        // =========================================================
        // FILTRO GENERAL Y SELECCIÓN DE GRUPO
        // =========================================================
        private GrupoRowItem? _selectedGrupo;
        public GrupoRowItem? SelectedGrupo
        {
            get => _selectedGrupo;
            set
            {
                if (SetProperty(ref _selectedGrupo, value))
                {
                    OnPropertyChanged(nameof(TituloFiltroGrupo));
                    if (value != null)
                    {
                        DetalleGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                        AcademicoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                        ExternoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                    }
                    FiltrarTablasRelacionadas();
                }
            }
        }

        public string TituloFiltroGrupo => SelectedGrupo != null
            ? $"Filtrando por Grupo #{SelectedGrupo.GrupoId} • {SelectedGrupo.Descripcion}"
            : "Mostrando todos los registros";

        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    FiltrarTablasRelacionadas();
                }
            }
        }

        private string _statusMessage = "Listo.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

        public string ConteoGrupos => $"{Grupos.Count} registros";
        public string ConteoDetalle => $"{GruposDetalle.Count} registros";
        public string ConteoAcademico => $"{Academicos.Count} registros";
        public string ConteoExterno => $"{Externos.Count} registros";

        // =========================================================
        // FORMULARIO 1: dbo.TblGrupos
        // =========================================================
        private string _grupoDescripcion = string.Empty;
        public string GrupoDescripcion
        {
            get => _grupoDescripcion;
            set => SetProperty(ref _grupoDescripcion, value);
        }

        private string _grupoTipo = "Académico";
        public string GrupoTipo
        {
            get => _grupoTipo;
            set => SetProperty(ref _grupoTipo, value);
        }

        private string _grupoEstadoSeleccionado = "Activo";
        public string GrupoEstadoSeleccionado
        {
            get => _grupoEstadoSeleccionado;
            set => SetProperty(ref _grupoEstadoSeleccionado, value);
        }

        public string BotonGrupoTexto => _grupoIdEdicion == 0 ? "+ Crear Grupo" : "💾 Actualizar Grupo";

        // =========================================================
        // FORMULARIO 2: dbo.TblGruposDetalle
        // =========================================================
        private GrupoComboItem? _detalleGrupoSeleccionado;
        public GrupoComboItem? DetalleGrupoSeleccionado
        {
            get => _detalleGrupoSeleccionado;
            set => SetProperty(ref _detalleGrupoSeleccionado, value);
        }

        private PersonaComboItem? _detallePersonaSeleccionada;
        public PersonaComboItem? DetallePersonaSeleccionada
        {
            get => _detallePersonaSeleccionada;
            set => SetProperty(ref _detallePersonaSeleccionada, value);
        }

        private string _detalleTipo = "Estudiante";
        public string DetalleTipo
        {
            get => _detalleTipo;
            set => SetProperty(ref _detalleTipo, value);
        }

        private string _detalleEstado = "Habilitado";
        public string DetalleEstado
        {
            get => _detalleEstado;
            set => SetProperty(ref _detalleEstado, value);
        }

        private DateTime? _detalleFecha = DateTime.Today;
        public DateTime? DetalleFecha
        {
            get => _detalleFecha;
            set => SetProperty(ref _detalleFecha, value);
        }

        public string BotonDetalleTexto => _grupoDetalleIdEdicion == 0 ? "+ Agregar Integrante" : "💾 Actualizar Integrante";

        // =========================================================
        // FORMULARIO 3: dbo.TblAcademico
        // =========================================================
        private GrupoComboItem? _academicoGrupoSeleccionado;
        public GrupoComboItem? AcademicoGrupoSeleccionado
        {
            get => _academicoGrupoSeleccionado;
            set => SetProperty(ref _academicoGrupoSeleccionado, value);
        }

        private MateriaComboItem? _academicoMateriaSeleccionada;
        public MateriaComboItem? AcademicoMateriaSeleccionada
        {
            get => _academicoMateriaSeleccionada;
            set => SetProperty(ref _academicoMateriaSeleccionada, value);
        }

        private string _academicoNombreGrupo = string.Empty;
        public string AcademicoNombreGrupo
        {
            get => _academicoNombreGrupo;
            set => SetProperty(ref _academicoNombreGrupo, value);
        }

        public string BotonAcademicoTexto => !_esEdicionAcademico ? "+ Vincular Académico" : "💾 Actualizar Académico";

        // =========================================================
        // FORMULARIO 4: dbo.TblExterno
        // =========================================================
        private GrupoComboItem? _externoGrupoSeleccionado;
        public GrupoComboItem? ExternoGrupoSeleccionado
        {
            get => _externoGrupoSeleccionado;
            set => SetProperty(ref _externoGrupoSeleccionado, value);
        }

        private string _externoNombre = string.Empty;
        public string ExternoNombre
        {
            get => _externoNombre;
            set => SetProperty(ref _externoNombre, value);
        }

        public string BotonExternoTexto => !_esEdicionExterno ? "+ Vincular Externo" : "💾 Actualizar Externo";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand RefreshCommand { get; }
        public ICommand ClearSelectionCommand { get; }

        // Grupo
        public ICommand GuardarGrupoCommand { get; }
        public ICommand LimpiarGrupoCommand { get; }
        public ICommand EditarGrupoCommand { get; }
        public ICommand ToggleEstadoGrupoCommand { get; }
        public ICommand EliminarGrupoCommand { get; }

        // GrupoDetalle
        public ICommand GuardarDetalleCommand { get; }
        public ICommand LimpiarDetalleCommand { get; }
        public ICommand EditarDetalleCommand { get; }
        public ICommand ToggleEstadoDetalleCommand { get; }
        public ICommand EliminarDetalleCommand { get; }

        // Academico
        public ICommand GuardarAcademicoCommand { get; }
        public ICommand LimpiarAcademicoCommand { get; }
        public ICommand EditarAcademicoCommand { get; }
        public ICommand EliminarAcademicoCommand { get; }

        // Externo
        public ICommand GuardarExternoCommand { get; }
        public ICommand LimpiarExternoCommand { get; }
        public ICommand EditarExternoCommand { get; }
        public ICommand EliminarExternoCommand { get; }

        public GruposViewModel(
            IGrupoDao grupoDao,
            IGrupoDetalleDao grupoDetalleDao,
            IAcademicoDao academicoDao,
            IExternoDao externoDao,
            IMateriaDao materiaDao,
            IPersonasDao personasDao)
        {
            _grupoDao = grupoDao ?? throw new ArgumentNullException(nameof(grupoDao));
            _grupoDetalleDao = grupoDetalleDao ?? throw new ArgumentNullException(nameof(grupoDetalleDao));
            _academicoDao = academicoDao ?? throw new ArgumentNullException(nameof(academicoDao));
            _externoDao = externoDao ?? throw new ArgumentNullException(nameof(externoDao));
            _materiaDao = materiaDao ?? throw new ArgumentNullException(nameof(materiaDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));

            RefreshCommand = new AsyncRelayCommand(_ => CargarTodoAsync());
            ClearSelectionCommand = new RelayCommand(_ =>
            {
                SelectedGrupo = null;
                SearchText = string.Empty;
            });

            // Comandos Grupo
            GuardarGrupoCommand = new AsyncRelayCommand(_ => GuardarGrupoAsync());
            LimpiarGrupoCommand = new RelayCommand(_ => LimpiarGrupo());
            EditarGrupoCommand = new RelayCommand(p => CargarGrupoParaEdicion(p as GrupoRowItem));
            ToggleEstadoGrupoCommand = new AsyncRelayCommand(p => AlternarEstadoGrupoAsync(p as GrupoRowItem));
            EliminarGrupoCommand = new AsyncRelayCommand(p => EliminarGrupoAsync(p as GrupoRowItem));

            // Comandos GrupoDetalle
            GuardarDetalleCommand = new AsyncRelayCommand(_ => GuardarDetalleAsync());
            LimpiarDetalleCommand = new RelayCommand(_ => LimpiarDetalle());
            EditarDetalleCommand = new RelayCommand(p => CargarDetalleParaEdicion(p as GrupoDetalleRowItem));
            ToggleEstadoDetalleCommand = new AsyncRelayCommand(p => AlternarEstadoDetalleAsync(p as GrupoDetalleRowItem));
            EliminarDetalleCommand = new AsyncRelayCommand(p => EliminarDetalleAsync(p as GrupoDetalleRowItem));

            // Comandos Academico
            GuardarAcademicoCommand = new AsyncRelayCommand(_ => GuardarAcademicoAsync());
            LimpiarAcademicoCommand = new RelayCommand(_ => LimpiarAcademico());
            EditarAcademicoCommand = new RelayCommand(p => CargarAcademicoParaEdicion(p as AcademicoRowItem));
            EliminarAcademicoCommand = new AsyncRelayCommand(p => EliminarAcademicoAsync(p as AcademicoRowItem));

            // Comandos Externo
            GuardarExternoCommand = new AsyncRelayCommand(_ => GuardarExternoAsync());
            LimpiarExternoCommand = new RelayCommand(_ => LimpiarExterno());
            EditarExternoCommand = new RelayCommand(p => CargarExternoParaEdicion(p as ExternoRowItem));
            EliminarExternoCommand = new AsyncRelayCommand(p => EliminarExternoAsync(p as ExternoRowItem));

            _ = CargarTodoAsync();
        }

        // =========================================================
        // CARGA GENERAL
        // =========================================================
        public async Task CargarTodoAsync()
        {
            try
            {
                StatusMessage = "Sincronizando tablas de grupos, detalle, académico y externo...";

                var gruposLista = await SafeLoadAsync(() => _grupoDao.ObtenerTodos());
                _detallesCache = await SafeLoadAsync(() => _grupoDetalleDao.ObtenerTodos());
                _academicosCache = await SafeLoadAsync(() => _academicoDao.ObtenerTodos());
                _externosCache = await SafeLoadAsync(() => _externoDao.ObtenerTodos());
                _materiasCache = await SafeLoadAsync(() => _materiaDao.ObtenerTodos());
                _personasCache = await SafeLoadAsync(() => _personasDao.ObtenerTodos());

                Grupos.Clear();
                GruposCombo.Clear();
                foreach (var g in gruposLista)
                {
                    Grupos.Add(new GrupoRowItem(g.GrupoId, g.Descripcion, g.TipoGrupo, g.Estado));
                    GruposCombo.Add(new GrupoComboItem(g.GrupoId, $"#{g.GrupoId} - {g.Descripcion}"));
                }

                PersonasCombo.Clear();
                foreach (var p in _personasCache)
                {
                    PersonasCombo.Add(new PersonaComboItem(p.PersonaId, $"{p.NombreCompleto()} ({p.NumeroCarnet})"));
                }

                MateriasCombo.Clear();
                foreach (var m in _materiasCache)
                {
                    MateriasCombo.Add(new MateriaComboItem(m.MateriaId, $"{m.Codigo} - {m.Nombre}"));
                }

                if (DetalleGrupoSeleccionado == null && GruposCombo.Count > 0)
                    DetalleGrupoSeleccionado = GruposCombo.First();
                if (AcademicoGrupoSeleccionado == null && GruposCombo.Count > 0)
                    AcademicoGrupoSeleccionado = GruposCombo.First();
                if (ExternoGrupoSeleccionado == null && GruposCombo.Count > 0)
                    ExternoGrupoSeleccionado = GruposCombo.First();
                if (DetallePersonaSeleccionada == null && PersonasCombo.Count > 0)
                    DetallePersonaSeleccionada = PersonasCombo.First();
                if (AcademicoMateriaSeleccionada == null && MateriasCombo.Count > 0)
                    AcademicoMateriaSeleccionada = MateriasCombo.First();

                FiltrarTablasRelacionadas();

                OnPropertyChanged(nameof(ConteoGrupos));
                StatusMessage = "Datos sincronizados correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al cargar tablas: {ex.Message}";
            }
        }

        private void FiltrarTablasRelacionadas()
        {
            int? grupoIdFiltro = SelectedGrupo?.GrupoId;
            string q = SearchText?.Trim() ?? string.Empty;

            // TblGruposDetalle
            GruposDetalle.Clear();
            var detQuery = _detallesCache.AsEnumerable();
            if (grupoIdFiltro.HasValue)
                detQuery = detQuery.Where(d => d.GrupoId == grupoIdFiltro.Value);

            foreach (var d in detQuery)
            {
                var persona = _personasCache.FirstOrDefault(p => p.PersonaId == d.PersonaId);
                string nombrePersona = persona != null ? persona.NombreCompleto() : $"Persona #{d.PersonaId}";
                string ciPersona = persona?.NumeroCarnet ?? "---";

                if (!string.IsNullOrEmpty(q) &&
                    !nombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !ciPersona.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !d.Tipo.Contains(q, StringComparison.OrdinalIgnoreCase))
                    continue;

                GruposDetalle.Add(new GrupoDetalleRowItem(
                    d.GrupoDetalleId, d.GrupoId, d.PersonaId,
                    nombrePersona, ciPersona, d.Fecha, d.Tipo, d.Estado));
            }

            // TblAcademico
            Academicos.Clear();
            var acaQuery = _academicosCache.AsEnumerable();
            if (grupoIdFiltro.HasValue)
                acaQuery = acaQuery.Where(a => a.GrupoId == grupoIdFiltro.Value);

            foreach (var a in acaQuery)
            {
                var mat = _materiasCache.FirstOrDefault(m => m.MateriaId == a.MateriaId);
                string nombreMat = mat != null ? $"{mat.Codigo} - {mat.Nombre}" : $"Materia #{a.MateriaId}";

                if (!string.IsNullOrEmpty(q) &&
                    !a.NombreGrupo.Contains(q, StringComparison.OrdinalIgnoreCase) &&
                    !nombreMat.Contains(q, StringComparison.OrdinalIgnoreCase))
                    continue;

                Academicos.Add(new AcademicoRowItem(a.GrupoId, a.MateriaId, nombreMat, a.NombreGrupo));
            }

            // TblExterno
            Externos.Clear();
            var extQuery = _externosCache.AsEnumerable();
            if (grupoIdFiltro.HasValue)
                extQuery = extQuery.Where(e => e.GrupoId == grupoIdFiltro.Value);

            foreach (var e in extQuery)
            {
                if (!string.IsNullOrEmpty(q) &&
                    !e.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase))
                    continue;

                Externos.Add(new ExternoRowItem(e.GrupoId, e.Nombre));
            }

            OnPropertyChanged(nameof(ConteoDetalle));
            OnPropertyChanged(nameof(ConteoAcademico));
            OnPropertyChanged(nameof(ConteoExterno));
        }

        // =========================================================
        // CRUD 1: dbo.TblGrupos
        // =========================================================
        private async Task GuardarGrupoAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(GrupoDescripcion))
                {
                    StatusMessage = "Ingrese la descripción del grupo.";
                    return;
                }

                bool activo = GrupoEstadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase);
                var entidad = new Grupo(_grupoIdEdicion, GrupoDescripcion.Trim(), activo, GrupoTipo);

                if (_grupoIdEdicion == 0)
                    await _grupoDao.Crear(entidad);
                else
                    await _grupoDao.Actualizar(entidad);

                LimpiarGrupo();
                await CargarTodoAsync();
                StatusMessage = "Grupo guardado correctamente en dbo.TblGrupos.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error en Grupo: {ex.Message}";
            }
        }

        private void CargarGrupoParaEdicion(GrupoRowItem? item)
        {
            if (item == null) return;
            _grupoIdEdicion = item.GrupoId;
            GrupoDescripcion = item.Descripcion;
            GrupoTipo = item.TipoGrupo;
            GrupoEstadoSeleccionado = item.EsActivo ? "Activo" : "Inactivo";
            OnPropertyChanged(nameof(BotonGrupoTexto));
            StatusMessage = $"Editando Grupo #{item.GrupoId}...";
        }

        private async Task AlternarEstadoGrupoAsync(GrupoRowItem? item)
        {
            if (item == null) return;
            try
            {
                var actualizado = new Grupo(item.GrupoId, item.Descripcion, !item.EsActivo, item.TipoGrupo);
                await _grupoDao.Actualizar(actualizado);
                await CargarTodoAsync();
                StatusMessage = $"Estado del Grupo #{item.GrupoId} actualizado.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al cambiar estado de grupo: {ex.Message}";
            }
        }

        private async Task EliminarGrupoAsync(GrupoRowItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Eliminar el grupo '{item.Descripcion}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _grupoDao.Eliminar(item.GrupoId);
                await CargarTodoAsync();
                StatusMessage = $"Grupo #{item.GrupoId} eliminado.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"No se pudo eliminar el grupo: {ex.Message}";
            }
        }

        private void LimpiarGrupo()
        {
            _grupoIdEdicion = 0;
            GrupoDescripcion = string.Empty;
            GrupoTipo = "Académico";
            GrupoEstadoSeleccionado = "Activo";
            OnPropertyChanged(nameof(BotonGrupoTexto));
        }

        // =========================================================
        // CRUD 2: dbo.TblGruposDetalle (Habilitado = true / Suspendido = false)
        // =========================================================
        private async Task GuardarDetalleAsync()
        {
            try
            {
                if (DetalleGrupoSeleccionado == null || DetallePersonaSeleccionada == null)
                {
                    StatusMessage = "Seleccione el Grupo y la Persona para agregar al detalle.";
                    return;
                }

                DateTime fecha = DetalleFecha ?? DateTime.Now;
                string estadoValor = DetalleEstado.Equals("Habilitado", StringComparison.OrdinalIgnoreCase)
                    ? "Habilitado"
                    : "Suspendido";

                var entidad = new GrupoDetalle(
                    _grupoDetalleIdEdicion,
                    DetallePersonaSeleccionada.PersonaId,
                    DetalleGrupoSeleccionado.GrupoId,
                    fecha,
                    DetalleTipo,
                    estadoValor);

                if (_grupoDetalleIdEdicion == 0)
                    await _grupoDetalleDao.Crear(entidad);
                else
                    await _grupoDetalleDao.Actualizar(entidad);

                LimpiarDetalle();
                await CargarTodoAsync();
                StatusMessage = "Integrante guardado en dbo.TblGruposDetalle.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error en Detalle de Grupo: {ex.Message}";
            }
        }

        private void CargarDetalleParaEdicion(GrupoDetalleRowItem? item)
        {
            if (item == null) return;
            _grupoDetalleIdEdicion = item.GrupoDetalleId;
            DetalleGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == item.GrupoId);
            DetallePersonaSeleccionada = PersonasCombo.FirstOrDefault(p => p.PersonaId == item.PersonaId);
            DetalleTipo = item.Tipo;
            DetalleEstado = item.EsHabilitado ? "Habilitado" : "Suspendido";
            DetalleFecha = item.Fecha;
            OnPropertyChanged(nameof(BotonDetalleTexto));
            StatusMessage = $"Editando Detalle #{item.GrupoDetalleId}...";
        }

        private async Task AlternarEstadoDetalleAsync(GrupoDetalleRowItem? item)
        {
            if (item == null) return;
            try
            {
                string nuevoEstado = item.EsHabilitado ? "Suspendido" : "Habilitado";
                var actualizado = new GrupoDetalle(
                    item.GrupoDetalleId, item.PersonaId, item.GrupoId,
                    item.Fecha, item.Tipo, nuevoEstado);

                await _grupoDetalleDao.Actualizar(actualizado);
                await CargarTodoAsync();
                StatusMessage = $"Estado del integrante #{item.GrupoDetalleId} cambiado a {nuevoEstado}.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al cambiar estado en detalle: {ex.Message}";
            }
        }

        private async Task EliminarDetalleAsync(GrupoDetalleRowItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Quitar a {item.NombrePersona} del grupo?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _grupoDetalleDao.Eliminar(item.GrupoDetalleId);
                await CargarTodoAsync();
                StatusMessage = "Integrante eliminado de dbo.TblGruposDetalle.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al eliminar detalle: {ex.Message}";
            }
        }

        private void LimpiarDetalle()
        {
            _grupoDetalleIdEdicion = 0;
            DetalleTipo = "Estudiante";
            DetalleEstado = "Habilitado";
            DetalleFecha = DateTime.Today;
            OnPropertyChanged(nameof(BotonDetalleTexto));
        }

        // =========================================================
        // CRUD 3: dbo.TblAcademico
        // =========================================================
        private async Task GuardarAcademicoAsync()
        {
            try
            {
                if (AcademicoGrupoSeleccionado == null || AcademicoMateriaSeleccionada == null || string.IsNullOrWhiteSpace(AcademicoNombreGrupo))
                {
                    StatusMessage = "Seleccione Grupo, Materia y escriba el Nombre del Grupo Académico.";
                    return;
                }

                var entidad = new Academico(
                    AcademicoGrupoSeleccionado.GrupoId,
                    AcademicoMateriaSeleccionada.MateriaId,
                    AcademicoNombreGrupo.Trim());

                if (!_esEdicionAcademico)
                    await _academicoDao.Crear(entidad);
                else
                    await _academicoDao.Actualizar(entidad);

                LimpiarAcademico();
                await CargarTodoAsync();
                StatusMessage = "Registro guardado en dbo.TblAcademico.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error en Académico: {ex.Message}";
            }
        }

        private void CargarAcademicoParaEdicion(AcademicoRowItem? item)
        {
            if (item == null) return;
            _esEdicionAcademico = true;
            AcademicoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == item.GrupoId);
            AcademicoMateriaSeleccionada = MateriasCombo.FirstOrDefault(m => m.MateriaId == item.MateriaId);
            AcademicoNombreGrupo = item.NombreGrupo;
            OnPropertyChanged(nameof(BotonAcademicoTexto));
            StatusMessage = $"Editando asignación académica del Grupo #{item.GrupoId}...";
        }

        private async Task EliminarAcademicoAsync(AcademicoRowItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Eliminar la asignación académica '{item.NombreGrupo}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _academicoDao.Eliminar(item.GrupoId);
                await CargarTodoAsync();
                StatusMessage = "Asignación académica eliminada.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al eliminar académico: {ex.Message}";
            }
        }

        private void LimpiarAcademico()
        {
            _esEdicionAcademico = false;
            AcademicoNombreGrupo = string.Empty;
            OnPropertyChanged(nameof(BotonAcademicoTexto));
        }

        // =========================================================
        // CRUD 4: dbo.TblExterno
        // =========================================================
        private async Task GuardarExternoAsync()
        {
            try
            {
                if (ExternoGrupoSeleccionado == null || string.IsNullOrWhiteSpace(ExternoNombre))
                {
                    StatusMessage = "Seleccione el Grupo y escriba el nombre externo.";
                    return;
                }

                var entidad = new Externo(ExternoGrupoSeleccionado.GrupoId, ExternoNombre.Trim());

                if (!_esEdicionExterno)
                    await _externoDao.Crear(entidad);
                else
                    await _externoDao.Actualizar(entidad);

                LimpiarExterno();
                await CargarTodoAsync();
                StatusMessage = "Registro guardado en dbo.TblExterno.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error en Externo: {ex.Message}";
            }
        }

        private void CargarExternoParaEdicion(ExternoRowItem? item)
        {
            if (item == null) return;
            _esEdicionExterno = true;
            ExternoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == item.GrupoId);
            ExternoNombre = item.NombreExterno;
            OnPropertyChanged(nameof(BotonExternoTexto));
            StatusMessage = $"Editando grupo externo #{item.GrupoId}...";
        }

        private async Task EliminarExternoAsync(ExternoRowItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Eliminar el registro externo '{item.NombreExterno}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _externoDao.Eliminar(item.GrupoId);
                await CargarTodoAsync();
                StatusMessage = "Registro externo eliminado.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al eliminar externo: {ex.Message}";
            }
        }

        private void LimpiarExterno()
        {
            _esEdicionExterno = false;
            ExternoNombre = string.Empty;
            OnPropertyChanged(nameof(BotonExternoTexto));
        }

        private static async Task<List<T>> SafeLoadAsync<T>(Func<Task<List<T>>> loader)
        {
            try
            {
                return await loader() ?? new List<T>();
            }
            catch
            {
                return new List<T>();
            }
        }
    }

    // =========================================================
    // MODELOS VISUALES PARA FILAS Y COMBOBOX
    // =========================================================
    public sealed record GrupoComboItem(int GrupoId, string DisplayText)
    {
        public override string ToString() => DisplayText;
    }

    public sealed record PersonaComboItem(int PersonaId, string DisplayText)
    {
        public override string ToString() => DisplayText;
    }

    public sealed record MateriaComboItem(int MateriaId, string DisplayText)
    {
        public override string ToString() => DisplayText;
    }

    public sealed record GrupoRowItem(
        int GrupoId,
        string Descripcion,
        string TipoGrupo,
        bool EsActivo)
    {
        public string EstadoTexto => EsActivo ? "Activo" : "Inactivo";
    }

    public sealed record GrupoDetalleRowItem(
        int GrupoDetalleId,
        int GrupoId,
        int PersonaId,
        string NombrePersona,
        string CiPersona,
        DateTime Fecha,
        string Tipo,
        string Estado)
    {
        public bool EsHabilitado =>
            Estado.Equals("Habilitado", StringComparison.OrdinalIgnoreCase) ||
            Estado.Equals("True", StringComparison.OrdinalIgnoreCase) ||
            Estado.Equals("Activo", StringComparison.OrdinalIgnoreCase) ||
            Estado == "1";

        public string EstadoTexto => EsHabilitado ? "Habilitado" : "Suspendido";
    }

    public sealed record AcademicoRowItem(
        int GrupoId,
        int MateriaId,
        string MateriaDescripcion,
        string NombreGrupo);

    public sealed record ExternoRowItem(
        int GrupoId,
        string NombreExterno);
}