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
    public class LaboratoriosAulasViewModel : ViewModelBase
    {
        private readonly IAreaDao _areaDao;
        private readonly IEdificioDao _edificioDao;
        private readonly IPisosDao _pisosDao;

        private int _areaIdEdicion = 0;

        // =========================================================
        // FORMULARIO: RELACIONES EN CASCADA (EDIFICIO -> PISO)
        // =========================================================
        private string _filtroEdificioBusqueda = string.Empty;
        public string FiltroEdificioBusqueda
        {
            get => _filtroEdificioBusqueda;
            set
            {
                if (SetProperty(ref _filtroEdificioBusqueda, value))
                {
                    EdificiosFiltradosView.Refresh();
                    var primero = EdificiosFiltradosView.Cast<EdificioItem>().FirstOrDefault();
                    if (primero != null)
                        EdificioSeleccionadoId = primero.EdificioId;
                }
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
            set => SetProperty(ref _pisoSeleccionadoId, value);
        }

        // =========================================================
        // FORMULARIO: DATOS DEL ÁREA
        // =========================================================
        private string _nombreArea = string.Empty;
        public string NombreArea
        {
            get => _nombreArea;
            set => SetProperty(ref _nombreArea, value);
        }

        private string _codigoAula = string.Empty;
        public string CodigoAula
        {
            get => _codigoAula;
            set => SetProperty(ref _codigoAula, value);
        }

        private string _capacidadTexto = "0";
        public string CapacidadTexto
        {
            get => _capacidadTexto;
            set => SetProperty(ref _capacidadTexto, value);
        }

        private bool _estadoArea = true;
        public bool EstadoArea
        {
            get => _estadoArea;
            set => SetProperty(ref _estadoArea, value);
        }

        // =========================================================
        // BUSCADOR Y FILTROS DE TABLA
        // =========================================================
        private string _buscarArea = string.Empty;
        public string BuscarArea
        {
            get => _buscarArea;
            set
            {
                if (SetProperty(ref _buscarArea, value))
                {
                    AreasView.Refresh();
                    OnPropertyChanged(nameof(PaginacionTexto));
                }
            }
        }

        private string _filtroEstadoSeleccionado = "Todos";
        public string FiltroEstadoSeleccionado
        {
            get => _filtroEstadoSeleccionado;
            set
            {
                if (SetProperty(ref _filtroEstadoSeleccionado, value))
                {
                    AreasView.Refresh();
                    OnPropertyChanged(nameof(PaginacionTexto));
                }
            }
        }

        private string _filtroTipoSeleccionado = "Todos";
        public string FiltroTipoSeleccionado
        {
            get => _filtroTipoSeleccionado;
            set
            {
                if (SetProperty(ref _filtroTipoSeleccionado, value))
                {
                    AreasView.Refresh();
                    OnPropertyChanged(nameof(PaginacionTexto));
                }
            }
        }

        // =========================================================
        // COLECCIONES Y VISTAS
        // =========================================================
        public ObservableCollection<EdificioItem> Edificios { get; } = new();
        public ObservableCollection<PisoItem> TodosLosPisos { get; } = new();
        public ObservableCollection<AreaVisualItem> Areas { get; } = new();

        public ICollectionView EdificiosFiltradosView { get; }
        public ICollectionView PisosFiltradosView { get; }
        public ICollectionView AreasView { get; }

        public string TotalAreasLabel => $"Total: {Areas.Count} aulas/labs";

        public string PaginacionTexto =>
            $"Mostrando {AreasView.Cast<object>().Count()} de {Areas.Count} registros";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarAreaCommand { get; }
        public ICommand CancelarAreaCommand { get; }
        public ICommand EditarAreaCommand { get; }
        public ICommand AlternarEstadoAreaCommand { get; }
        public ICommand EliminarAreaCommand { get; }
        public ICommand ExportarAreasCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public LaboratoriosAulasViewModel(
            IAreaDao areaDao,
            IEdificioDao edificioDao,
            IPisosDao pisosDao)
        {
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _edificioDao = edificioDao ?? throw new ArgumentNullException(nameof(edificioDao));
            _pisosDao = pisosDao ?? throw new ArgumentNullException(nameof(pisosDao));

            // Filtro de Edificios
            EdificiosFiltradosView = new ListCollectionView(Edificios);
            EdificiosFiltradosView.Filter = item =>
            {
                if (item is not EdificioItem ed) return false;
                if (string.IsNullOrWhiteSpace(FiltroEdificioBusqueda)) return true;
                return ed.Nombre.Contains(FiltroEdificioBusqueda.Trim(), StringComparison.OrdinalIgnoreCase);
            };

            // Filtro de Pisos en cascada según el Edificio seleccionado
            PisosFiltradosView = new ListCollectionView(TodosLosPisos);
            PisosFiltradosView.Filter = item =>
            {
                if (item is not PisoItem p) return false;
                if (!EdificioSeleccionadoId.HasValue) return false;
                return p.EdificioId == EdificioSeleccionadoId.Value;
            };

            // Filtro y Ordenamiento Ascendente por ID en la Tabla de Áreas
            AreasView = CollectionViewSource.GetDefaultView(Areas);
            AreasView.Filter = FiltrarAreas;
            AreasView.SortDescriptions.Clear();
            AreasView.SortDescriptions.Add(new SortDescription(nameof(AreaVisualItem.AreaId), ListSortDirection.Ascending));

            // Comandos
            GuardarAreaCommand = new AsyncRelayCommand(_ => GuardarAreaAsync());
            CancelarAreaCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarAreaCommand = new RelayCommand(p => CargarParaEdicion(p as AreaVisualItem));
            AlternarEstadoAreaCommand = new AsyncRelayCommand(p => AlternarEstadoAsync(p as AreaVisualItem));
            EliminarAreaCommand = new AsyncRelayCommand(p => EliminarAreaAsync(p as AreaVisualItem));
            ExportarAreasCommand = new RelayCommand(_ =>
                MessageBox.Show("Exportación de espacios en desarrollo.", "Exportar", MessageBoxButton.OK, MessageBoxImage.Information));

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGA DE DATOS DESDE API
        // =========================================================
        public async Task CargarDatosAsync()
        {
            // 1. Cargar Edificios y Pisos para los desplegables
            try
            {
                var edificiosApi = await _edificioDao.ObtenerTodos();
                var pisosApi = await _pisosDao.ObtenerTodos();

                Edificios.Clear();
                foreach (var e in edificiosApi.OrderBy(x => x.EdificioId))
                    Edificios.Add(new EdificioItem(e));

                TodosLosPisos.Clear();
                foreach (var p in pisosApi.OrderBy(x => x.PisoId))
                    TodosLosPisos.Add(new PisoItem(p));

                EdificiosFiltradosView.Refresh();

                if (!EdificioSeleccionadoId.HasValue && Edificios.Count > 0)
                    EdificioSeleccionadoId = Edificios.First().EdificioId;

                PisosFiltradosView.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar edificios y pisos: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }

            // 2. Cargar Áreas / Laboratorios ordenados de menor a mayor por ID
            try
            {
                var areasApi = await _areaDao.ObtenerTodos();

                Areas.Clear();
                foreach (var a in areasApi.OrderBy(x => x.AreaId))
                {
                    var piso = TodosLosPisos.FirstOrDefault(p => p.PisoId == a.PisoId);
                    var edificio = piso != null
                        ? Edificios.FirstOrDefault(e => e.EdificioId == piso.EdificioId)
                        : null;

                    string ubicacion = (edificio != null && piso != null)
                        ? $"{edificio.Nombre} - {piso.Nombre}"
                        : $"Piso #{a.PisoId}";

                    int edId = edificio?.EdificioId ?? 0;

                    Areas.Add(new AreaVisualItem(a, ubicacion, edId));
                }

                AreasView.Refresh();
                OnPropertyChanged(nameof(TotalAreasLabel));
                OnPropertyChanged(nameof(PaginacionTexto));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar espacios: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // LÓGICA DE FILTRADO DE TABLA
        // =========================================================
        private bool FiltrarAreas(object item)
        {
            if (item is not AreaVisualItem area)
                return false;

            if (FiltroEstadoSeleccionado == "Activos" && !area.Estado)
                return false;
            if (FiltroEstadoSeleccionado == "Inactivos" && area.Estado)
                return false;

            if (FiltroTipoSeleccionado == "Laboratorios" &&
                !area.Nombre.Contains("Lab", StringComparison.OrdinalIgnoreCase))
                return false;

            if (FiltroTipoSeleccionado == "Aulas" &&
                !area.Nombre.Contains("Aula", StringComparison.OrdinalIgnoreCase))
                return false;

            if (string.IsNullOrWhiteSpace(BuscarArea))
                return true;

            string q = BuscarArea.Trim();
            return area.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase)
                || area.CodigoAula.Contains(q, StringComparison.OrdinalIgnoreCase)
                || area.Ubicacion.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // GUARDAR (CREAR / ACTUALIZAR)
        // =========================================================
        private async Task GuardarAreaAsync()
        {
            try
            {
                if (!PisoSeleccionadoId.HasValue || PisoSeleccionadoId.Value <= 0)
                {
                    MessageBox.Show("Debe seleccionar un Edificio y un Piso válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombreArea) || string.IsNullOrWhiteSpace(CodigoAula))
                {
                    MessageBox.Show("El Nombre del Área y el Código son obligatorios.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int.TryParse(CapacidadTexto, out int capacidad);

                var entidad = new Area(
                    _areaIdEdicion,
                    PisoSeleccionadoId.Value,
                    NombreArea.Trim(),
                    capacidad,
                    EstadoArea,
                    CodigoAula.Trim().ToUpper());

                if (_areaIdEdicion == 0)
                {
                    await _areaDao.Crear(entidad);
                    MessageBox.Show("Espacio registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _areaDao.Actualizar(entidad);
                    MessageBox.Show("Espacio actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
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
                MessageBox.Show($"Error al guardar el área: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // ACCIONES DE TABLA
        // =========================================================
        private void CargarParaEdicion(AreaVisualItem? item)
        {
            if (item == null) return;

            _areaIdEdicion = item.AreaId;
            FiltroEdificioBusqueda = string.Empty;

            if (item.EdificioId > 0)
                EdificioSeleccionadoId = item.EdificioId;

            PisoSeleccionadoId = item.PisoId;
            NombreArea = item.Nombre;
            CodigoAula = item.CodigoAula;
            CapacidadTexto = item.CapacidadMaxima.ToString();
            EstadoArea = item.Estado;
        }

        private async Task AlternarEstadoAsync(AreaVisualItem? item)
        {
            if (item == null) return;

            try
            {
                var a = item.Entidad;
                bool nuevoEstado = !a.Estado;

                var actualizada = new Area(
                    a.AreaId,
                    a.PisoId,
                    a.Nombre,
                    a.CapacidadMaxima,
                    nuevoEstado,
                    a.CodigoAula);

                await _areaDao.Actualizar(actualizada);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task EliminarAreaAsync(AreaVisualItem? item)
        {
            if (item == null) return;

            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar el espacio \"{item.Nombre}\" (ID: {item.AreaId})?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmar != MessageBoxResult.Yes) return;

            try
            {
                await _areaDao.Eliminar(item.AreaId);

                if (_areaIdEdicion == item.AreaId)
                    LimpiarFormulario();

                await CargarDatosAsync();
                MessageBox.Show("Espacio eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el espacio: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LimpiarFormulario()
        {
            _areaIdEdicion = 0;
            FiltroEdificioBusqueda = string.Empty;
            NombreArea = string.Empty;
            CodigoAula = string.Empty;
            CapacidadTexto = "0";
            EstadoArea = true;
        }

        // =========================================================
        // CLASES AUXILIARES CON ToString() LIMPIO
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

        public sealed class AreaVisualItem
        {
            public Area Entidad { get; }
            public int AreaId => Entidad.AreaId;
            public int PisoId => Entidad.PisoId;
            public int EdificioId { get; }
            public string Nombre => Entidad.Nombre;
            public string CodigoAula => Entidad.CodigoAula;
            public int CapacidadMaxima => Entidad.CapacidadMaxima;
            public bool Estado => Entidad.Estado;
            public string Ubicacion { get; }

            public AreaVisualItem(Area entidad, string ubicacion, int edificioId)
            {
                Entidad = entidad;
                Ubicacion = ubicacion;
                EdificioId = edificioId;
            }
        }
    }
}