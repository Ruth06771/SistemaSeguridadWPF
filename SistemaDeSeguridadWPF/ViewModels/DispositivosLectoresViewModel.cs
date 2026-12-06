using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class DispositivosLectoresViewModel : ViewModelBase
    {
        private readonly ILectoresDao _lectoresDao;
        private readonly IAreaDao _areaDao;
        private readonly IEdificioDao _edificioDao;
        private readonly IPisosDao _pisosDao;

        private int _lectorIdEdicion = 0;
        private DateTime? _ultimoPingEdicion = null;

        // =========================================================
        // FORMULARIO: UBICACIÓN EN CASCADA (EDIFICIO -> PISO -> AULA)
        // =========================================================
        private string _filtroUbicacionTexto = string.Empty;
        public string FiltroUbicacionTexto
        {
            get => _filtroUbicacionTexto;
            set
            {
                if (SetProperty(ref _filtroUbicacionTexto, value))
                    AplicarFiltroRapidoUbicacion(value);
            }
        }

        private int? _edificioSeleccionadoId;
        public int? EdificioSeleccionadoId
        {
            get => _edificioSeleccionadoId;
            set
            {
                if (SetProperty(ref _edificioSeleccionadoId, value))
                {
                    PisosOpciones.Refresh();
                    OnPropertyChanged(nameof(HayPisosDisponibles));

                    var primerPiso = PisosOpciones.Cast<PisoItem>().FirstOrDefault();
                    PisoSeleccionadoId = primerPiso?.Id;
                }
            }
        }

        private int? _pisoSeleccionadoId;
        public int? PisoSeleccionadoId
        {
            get => _pisoSeleccionadoId;
            set
            {
                if (SetProperty(ref _pisoSeleccionadoId, value))
                {
                    AulasOpciones.Refresh();
                    OnPropertyChanged(nameof(HayAulasDisponibles));

                    var primeraAula = AulasOpciones.Cast<AulaItem>().FirstOrDefault();
                    AulaSeleccionadaId = primeraAula?.Id;
                }
            }
        }

        private int? _aulaSeleccionadaId;
        public int? AulaSeleccionadaId
        {
            get => _aulaSeleccionadaId;
            set
            {
                if (SetProperty(ref _aulaSeleccionadaId, value))
                    OnPropertyChanged(nameof(PuedeGuardar));
            }
        }

        public bool HayPisosDisponibles => PisosOpciones.Cast<object>().Any();
        public bool HayAulasDisponibles => AulasOpciones.Cast<object>().Any();

        // =========================================================
        // FORMULARIO: CONFIGURACIÓN TÉCNICA DEL LECTOR
        // =========================================================
        private string _codigoLector = string.Empty;
        public string CodigoLector
        {
            get => _codigoLector;
            set
            {
                if (SetProperty(ref _codigoLector, value))
                    OnPropertyChanged(nameof(PuedeGuardar));
            }
        }

        private string _direccionIP = string.Empty;
        public string DireccionIP
        {
            get => _direccionIP;
            set => SetProperty(ref _direccionIP, value);
        }

        private string _direccionMAC = string.Empty;
        public string DireccionMAC
        {
            get => _direccionMAC;
            set => SetProperty(ref _direccionMAC, value);
        }

        public ObservableCollection<string> TiposAccesoOpciones { get; } = new()
        {
            "Entrada",
            "Salida",
            "Entrada / Salida"
        };

        private string _tipoAccesoSeleccionado = "Entrada";
        public string TipoAccesoSeleccionado
        {
            get => _tipoAccesoSeleccionado;
            set => SetProperty(ref _tipoAccesoSeleccionado, value);
        }

        private bool _estadoLector = true;
        public bool EstadoLector
        {
            get => _estadoLector;
            set => SetProperty(ref _estadoLector, value);
        }

        public bool PuedeGuardar =>
            !string.IsNullOrWhiteSpace(CodigoLector) &&
            AulaSeleccionadaId.HasValue &&
            AulaSeleccionadaId.Value > 0;

        // =========================================================
        // BUSCADOR DE TABLA
        // =========================================================
        private string _buscarLector = string.Empty;
        public string BuscarLector
        {
            get => _buscarLector;
            set
            {
                if (SetProperty(ref _buscarLector, value))
                    LectoresView.Refresh();
            }
        }

        // =========================================================
        // COLECCIONES Y VISTAS (SINCRONIZADAS CON EL XAML)
        // =========================================================
        public ObservableCollection<EdificioItem> EdificiosOpciones { get; } = new();
        public ObservableCollection<PisoItem> TodosLosPisos { get; } = new();
        public ObservableCollection<AulaItem> TodasLasAulas { get; } = new();
        public ObservableCollection<LectorVisualItem> Lectores { get; } = new();

        public ICollectionView PisosOpciones { get; }
        public ICollectionView AulasOpciones { get; }
        public ICollectionView LectoresView { get; }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarLectorCommand { get; }
        public ICommand CancelarLectorCommand { get; }
        public ICommand EditarLectorCommand { get; }
        public ICommand AlternarEstadoLectorCommand { get; }
        public ICommand EliminarLectorCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public DispositivosLectoresViewModel(
            ILectoresDao lectoresDao,
            IAreaDao areaDao,
            IEdificioDao edificioDao,
            IPisosDao pisosDao)
        {
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _edificioDao = edificioDao ?? throw new ArgumentNullException(nameof(edificioDao));
            _pisosDao = pisosDao ?? throw new ArgumentNullException(nameof(pisosDao));

            PisosOpciones = new ListCollectionView(TodosLosPisos);
            PisosOpciones.Filter = item =>
            {
                if (item is not PisoItem p) return false;
                if (!EdificioSeleccionadoId.HasValue) return false;
                return p.EdificioId == EdificioSeleccionadoId.Value;
            };

            AulasOpciones = new ListCollectionView(TodasLasAulas);
            AulasOpciones.Filter = item =>
            {
                if (item is not AulaItem a) return false;
                if (!PisoSeleccionadoId.HasValue) return false;
                return a.PisoId == PisoSeleccionadoId.Value;
            };

            LectoresView = CollectionViewSource.GetDefaultView(Lectores);
            LectoresView.Filter = FiltrarLectores;

            GuardarLectorCommand = new AsyncRelayCommand(_ => GuardarLectorAsync());
            CancelarLectorCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarLectorCommand = new RelayCommand(p => CargarParaEdicion(p as LectorVisualItem));
            AlternarEstadoLectorCommand = new AsyncRelayCommand(p => AlternarEstadoAsync(p as LectorVisualItem));
            EliminarLectorCommand = new AsyncRelayCommand(p => EliminarLectorAsync(p as LectorVisualItem));

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var edificiosApi = await _edificioDao.ObtenerTodos();
                var pisosApi = await _pisosDao.ObtenerTodos();
                var areasApi = await _areaDao.ObtenerTodos();

                EdificiosOpciones.Clear();
                foreach (var e in edificiosApi.OrderBy(e => e.EdificioId))
                    EdificiosOpciones.Add(new EdificioItem(e));

                TodosLosPisos.Clear();
                foreach (var p in pisosApi.OrderBy(p => p.PisoId))
                    TodosLosPisos.Add(new PisoItem(p));

                TodasLasAulas.Clear();
                foreach (var a in areasApi.OrderBy(a => a.AreaId))
                    TodasLasAulas.Add(new AulaItem(a));

                if ((!EdificioSeleccionadoId.HasValue || EdificioSeleccionadoId.Value <= 0) && EdificiosOpciones.Count > 0)
                {
                    EdificioSeleccionadoId = EdificiosOpciones.First().Id;
                }
                else
                {
                    PisosOpciones.Refresh();
                    AulasOpciones.Refresh();
                    OnPropertyChanged(nameof(HayPisosDisponibles));
                    OnPropertyChanged(nameof(HayAulasDisponibles));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ubicaciones: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            try
            {
                var lectoresApi = await _lectoresDao.ObtenerTodos();

                Lectores.Clear();
                foreach (var l in lectoresApi.OrderBy(x => x.LectorId))
                {
                    var aula = TodasLasAulas.FirstOrDefault(a => a.Id == l.AreaId);
                    var piso = aula != null ? TodosLosPisos.FirstOrDefault(p => p.Id == aula.PisoId) : null;
                    var edificio = piso != null ? EdificiosOpciones.FirstOrDefault(e => e.Id == piso.EdificioId) : null;

                    Lectores.Add(new LectorVisualItem(
                        l,
                        edificio?.Texto ?? "Sin edificio",
                        piso?.Texto ?? "Sin piso",
                        aula?.Texto ?? $"Área #{l.AreaId}",
                        edificio?.Id ?? 0,
                        piso?.Id ?? 0
                    ));
                }

                LectoresView.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar lectores RFID: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // FILTRO RÁPIDO DE UBICACIÓN (EDIFICIO -> PISO -> AULA)
        // =========================================================
        private void AplicarFiltroRapidoUbicacion(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return;

            string q = texto.Trim();

            // 1. Buscar coincidencia directa en Aula / Laboratorio
            var aulaCoincidente = TodasLasAulas.FirstOrDefault(a =>
                a.Texto.Contains(q, StringComparison.OrdinalIgnoreCase));

            if (aulaCoincidente != null)
            {
                var pisoDeAula = TodosLosPisos.FirstOrDefault(p => p.Id == aulaCoincidente.PisoId);
                if (pisoDeAula != null)
                {
                    EdificioSeleccionadoId = pisoDeAula.EdificioId;
                    PisoSeleccionadoId = pisoDeAula.Id;
                    AulaSeleccionadaId = aulaCoincidente.Id;
                    return;
                }
            }

            // 2. Buscar coincidencia en Piso / Nivel
            var pisoCoincidente = TodosLosPisos.FirstOrDefault(p =>
                p.Texto.Contains(q, StringComparison.OrdinalIgnoreCase));

            if (pisoCoincidente != null)
            {
                EdificioSeleccionadoId = pisoCoincidente.EdificioId;
                PisoSeleccionadoId = pisoCoincidente.Id;
                return;
            }

            // 3. Buscar coincidencia en Edificio
            var edificioCoincidente = EdificiosOpciones.FirstOrDefault(e =>
                e.Texto.Contains(q, StringComparison.OrdinalIgnoreCase));

            if (edificioCoincidente != null)
            {
                EdificioSeleccionadoId = edificioCoincidente.Id;
            }
        }

        // =========================================================
        // FILTRADO DE TABLA DE LECTORES
        // =========================================================
        private bool FiltrarLectores(object item)
        {
            if (item is not LectorVisualItem lector)
                return false;

            if (string.IsNullOrWhiteSpace(BuscarLector))
                return true;

            string q = BuscarLector.Trim();
            return lector.LectorId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.Codigo.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.Edificio.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.Piso.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.Aula.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.DireccionIP.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.DireccionMAC.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.TipoAcceso.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // GUARDAR (CREAR / ACTUALIZAR)
        // =========================================================
        private async Task GuardarLectorAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CodigoLector))
                {
                    MessageBox.Show("El Identificador / Código del lector es obligatorio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!AulaSeleccionadaId.HasValue || AulaSeleccionadaId.Value <= 0)
                {
                    MessageBox.Show("Debe seleccionar un Edificio, Piso y Aula asignada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var entidad = new Lector(
                    _lectorIdEdicion,
                    AulaSeleccionadaId.Value,
                    CodigoLector.Trim().ToUpper(),
                    DireccionIP?.Trim() ?? string.Empty,
                    DireccionMAC?.Trim().ToUpper() ?? string.Empty,
                    string.IsNullOrWhiteSpace(TipoAccesoSeleccionado) ? "Entrada" : TipoAccesoSeleccionado,
                    EstadoLector,
                    _ultimoPingEdicion ?? DateTime.Now
                );

                if (_lectorIdEdicion == 0)
                {
                    await _lectoresDao.Crear(entidad);
                    MessageBox.Show("Lector RFID registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _lectoresDao.Actualizar(entidad);
                    MessageBox.Show("Lector RFID actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LimpiarFormulario();
                await CargarDatosAsync();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Dominio", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el lector: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // ACCIONES DE TABLA
        // =========================================================
        private void CargarParaEdicion(LectorVisualItem? item)
        {
            if (item == null) return;

            _lectorIdEdicion = item.LectorId;
            _ultimoPingEdicion = item.Entidad.UltimoPing;
            _filtroUbicacionTexto = string.Empty;
            OnPropertyChanged(nameof(FiltroUbicacionTexto));

            if (item.EdificioId > 0)
                EdificioSeleccionadoId = item.EdificioId;

            if (item.PisoId > 0)
                PisoSeleccionadoId = item.PisoId;

            AulaSeleccionadaId = item.AreaId;
            CodigoLector = item.Codigo;
            DireccionIP = item.DireccionIP;
            DireccionMAC = item.DireccionMAC;
            TipoAccesoSeleccionado = string.IsNullOrWhiteSpace(item.TipoAcceso) ? "Entrada" : item.TipoAcceso;
            EstadoLector = item.EstadoActivo;
        }

        private async Task AlternarEstadoAsync(LectorVisualItem? item)
        {
            if (item == null) return;

            try
            {
                var l = item.Entidad;
                var actualizado = new Lector(
                    l.LectorId,
                    l.AreaId,
                    l.Codigo,
                    l.Ip,
                    l.Mac,
                    l.TipoAcceso,
                    !l.Estado,
                    l.UltimoPing
                );

                await _lectoresDao.Actualizar(actualizado);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado del lector: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EliminarLectorAsync(LectorVisualItem? item)
        {
            if (item == null) return;

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de eliminar el lector '{item.Codigo}' (ID: {item.LectorId})?\nEsta acción no se puede deshacer.",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion != MessageBoxResult.Yes)
                return;

            try
            {
                await _lectoresDao.Eliminar(item.LectorId);

                if (_lectorIdEdicion == item.LectorId)
                    LimpiarFormulario();

                MessageBox.Show("Lector eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el lector: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _lectorIdEdicion = 0;
            _ultimoPingEdicion = null;
            _filtroUbicacionTexto = string.Empty;
            OnPropertyChanged(nameof(FiltroUbicacionTexto));

            CodigoLector = string.Empty;
            DireccionIP = string.Empty;
            DireccionMAC = string.Empty;
            TipoAccesoSeleccionado = "Entrada";
            EstadoLector = true;
        }

        // =========================================================
        // CLASES AUXILIARES (PROPIEDADES Id / Texto PARA EL XAML)
        // =========================================================
        public sealed class EdificioItem
        {
            public Edificio Entidad { get; }
            public int Id => Entidad.EdificioId;
            public string Texto => Entidad.Nombre;
            public EdificioItem(Edificio entidad) => Entidad = entidad;
            public override string ToString() => Texto;
        }

        public sealed class PisoItem
        {
            public Pisos Entidad { get; }
            public int Id => Entidad.PisoId;
            public int EdificioId => Entidad.EdificioId;
            public string Texto => string.IsNullOrWhiteSpace(Entidad.CodigoCorto)
                ? Entidad.Nombre
                : $"{Entidad.Nombre} ({Entidad.CodigoCorto})";
            public PisoItem(Pisos entidad) => Entidad = entidad;
            public override string ToString() => Texto;
        }

        public sealed class AulaItem
        {
            public Area Entidad { get; }
            public int Id => Entidad.AreaId;
            public int PisoId => Entidad.PisoId;
            public string Texto => $"{Entidad.Nombre} ({Entidad.CodigoAula})";
            public AulaItem(Area entidad) => Entidad = entidad;
            public override string ToString() => Texto;
        }

        public sealed class LectorVisualItem
        {
            public Lector Entidad { get; }
            public int LectorId => Entidad.LectorId;
            public int AreaId => Entidad.AreaId;
            public int EdificioId { get; }
            public int PisoId { get; }
            public string Codigo => Entidad.Codigo ?? string.Empty;
            public string Edificio { get; }
            public string Piso { get; }
            public string Aula { get; }
            public string DireccionIP => Entidad.Ip ?? string.Empty;
            public string DireccionMAC => Entidad.Mac ?? string.Empty;
            public string TipoAcceso => Entidad.TipoAcceso ?? "Entrada";
            public bool EstadoActivo => Entidad.Estado;

            public LectorVisualItem(
                Lector entidad,
                string edificio,
                string piso,
                string aula,
                int edificioId,
                int pisoId)
            {
                Entidad = entidad;
                Edificio = edificio;
                Piso = piso;
                Aula = aula;
                EdificioId = edificioId;
                PisoId = pisoId;
            }
        }
    }
}