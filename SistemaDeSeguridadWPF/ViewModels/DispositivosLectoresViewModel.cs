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
        private int? _edificioSeleccionadoId;
        public int? EdificioSeleccionadoId
        {
            get => _edificioSeleccionadoId;
            set
            {
                if (SetProperty(ref _edificioSeleccionadoId, value))
                {
                    PisosFiltradosView.Refresh();
                    var primerPiso = PisosFiltradosView.Cast<PisoItem>().FirstOrDefault();
                    PisoSeleccionadoId = primerPiso?.PisoId;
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
                    AulasFiltradasView.Refresh();
                    var primeraAula = AulasFiltradasView.Cast<AulaItem>().FirstOrDefault();
                    AreaSeleccionadaId = primeraAula?.AreaId;
                }
            }
        }

        private int? _areaSeleccionadaId;
        public int? AreaSeleccionadaId
        {
            get => _areaSeleccionadaId;
            set => SetProperty(ref _areaSeleccionadaId, value);
        }

        // =========================================================
        // FORMULARIO: CONFIGURACIÓN TÉCNICA DEL LECTOR
        // =========================================================
        private string _codigoLector = string.Empty;
        public string CodigoLector
        {
            get => _codigoLector;
            set => SetProperty(ref _codigoLector, value);
        }

        private string _direccionIp = string.Empty;
        public string DireccionIp
        {
            get => _direccionIp;
            set => SetProperty(ref _direccionIp, value);
        }

        private string _direccionMac = string.Empty;
        public string DireccionMac
        {
            get => _direccionMac;
            set => SetProperty(ref _direccionMac, value);
        }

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

        // =========================================================
        // BUSCADOR Y CONTADORES
        // =========================================================
        private string _buscarLector = string.Empty;
        public string BuscarLector
        {
            get => _buscarLector;
            set
            {
                if (SetProperty(ref _buscarLector, value))
                {
                    LectoresView.Refresh();
                    OnPropertyChanged(nameof(PaginacionTexto));
                }
            }
        }

        // =========================================================
        // COLECCIONES Y VISTAS
        // =========================================================
        public ObservableCollection<EdificioItem> Edificios { get; } = new();
        public ObservableCollection<PisoItem> TodosLosPisos { get; } = new();
        public ObservableCollection<AulaItem> TodasLasAulas { get; } = new();
        public ObservableCollection<LectorVisualItem> Lectores { get; } = new();

        public ICollectionView PisosFiltradosView { get; }
        public ICollectionView AulasFiltradasView { get; }
        public ICollectionView LectoresView { get; }

        public string TotalLectoresLabel => $"Total: {Lectores.Count} lectores registrados";

        public string PaginacionTexto =>
            $"Mostrando {LectoresView.Cast<object>().Count()} de {Lectores.Count} registros";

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

            PisosFiltradosView = new ListCollectionView(TodosLosPisos);
            PisosFiltradosView.Filter = item =>
            {
                if (item is not PisoItem p) return false;
                if (!EdificioSeleccionadoId.HasValue) return false;
                return p.EdificioId == EdificioSeleccionadoId.Value;
            };

            AulasFiltradasView = new ListCollectionView(TodasLasAulas);
            AulasFiltradasView.Filter = item =>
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

                Edificios.Clear();
                foreach (var e in edificiosApi)
                    Edificios.Add(new EdificioItem(e));

                TodosLosPisos.Clear();
                foreach (var p in pisosApi)
                    TodosLosPisos.Add(new PisoItem(p));

                TodasLasAulas.Clear();
                foreach (var a in areasApi)
                    TodasLasAulas.Add(new AulaItem(a));

                if (!EdificioSeleccionadoId.HasValue && Edificios.Count > 0)
                    EdificioSeleccionadoId = Edificios.First().EdificioId;

                PisosFiltradosView.Refresh();
                AulasFiltradasView.Refresh();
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
                    var aula = TodasLasAulas.FirstOrDefault(a => a.AreaId == l.AreaId);
                    var piso = aula != null ? TodosLosPisos.FirstOrDefault(p => p.PisoId == aula.PisoId) : null;
                    var edificio = piso != null ? Edificios.FirstOrDefault(e => e.EdificioId == piso.EdificioId) : null;

                    Lectores.Add(new LectorVisualItem(
                        l,
                        edificio?.Nombre ?? "Sin edificio",
                        piso?.Nombre ?? "Sin piso",
                        aula?.Nombre ?? $"Área #{l.AreaId}",
                        edificio?.EdificioId ?? 0,
                        piso?.PisoId ?? 0
                    ));
                }

                LectoresView.Refresh();
                OnPropertyChanged(nameof(TotalLectoresLabel));
                OnPropertyChanged(nameof(PaginacionTexto));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar lectores RFID: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // FILTRADO DE TABLA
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
                || lector.Aula.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.DireccionIP.Contains(q, StringComparison.OrdinalIgnoreCase)
                || lector.DireccionMAC.Contains(q, StringComparison.OrdinalIgnoreCase);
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

                if (!AreaSeleccionadaId.HasValue || AreaSeleccionadaId.Value <= 0)
                {
                    MessageBox.Show("Debe seleccionar un Edificio, Piso y Aula asignada.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var entidad = new Lector(
                    _lectorIdEdicion,
                    AreaSeleccionadaId.Value,
                    CodigoLector.Trim().ToUpper(),
                    DireccionIp.Trim(),
                    DireccionMac.Trim().ToUpper(),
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

            if (item.EdificioId > 0)
                EdificioSeleccionadoId = item.EdificioId;

            if (item.PisoId > 0)
                PisoSeleccionadoId = item.PisoId;

            AreaSeleccionadaId = item.AreaId;
            CodigoLector = item.Codigo;
            DireccionIp = item.DireccionIP;
            DireccionMac = item.DireccionMAC;
            TipoAccesoSeleccionado = string.IsNullOrWhiteSpace(item.TipoAcceso) ? "Entrada" : item.TipoAcceso;
            EstadoLector = item.EstadoBool;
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
            CodigoLector = string.Empty;
            DireccionIp = string.Empty;
            DireccionMac = string.Empty;
            TipoAccesoSeleccionado = "Entrada";
            EstadoLector = true;
        }

        // =========================================================
        // CLASES AUXILIARES
        // =========================================================
        public sealed class EdificioItem
        {
            public Edificio Entidad { get; }
            public int EdificioId => Entidad.EdificioId;
            public string Nombre => Entidad.Nombre;
            public EdificioItem(Edificio entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class PisoItem
        {
            public Pisos Entidad { get; }
            public int PisoId => Entidad.PisoId;
            public int EdificioId => Entidad.EdificioId;
            public string Nombre => Entidad.Nombre;
            public PisoItem(Pisos entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class AulaItem
        {
            public Area Entidad { get; }
            public int AreaId => Entidad.AreaId;
            public int PisoId => Entidad.PisoId;
            public string Nombre => $"{Entidad.Nombre} ({Entidad.CodigoAula})";
            public AulaItem(Area entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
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
            public bool EstadoBool => Entidad.Estado;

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