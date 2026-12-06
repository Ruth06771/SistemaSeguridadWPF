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
    public class InfraestructuraViewModel : ViewModelBase
    {
        private readonly IEdificioDao _edificioDao;
        private readonly IPisosDao _pisosDao;
        private readonly IAreaDao _areaDao;

        private int _edificioIdEdicion;
        private int _pisoIdEdicion;
        private int _areaIdEdicion;

        // =========================================================
        // 1. FORMULARIO EDIFICIOS
        // =========================================================
        private string _nombreEdificio = string.Empty;
        public string NombreEdificio
        {
            get => _nombreEdificio;
            set => SetProperty(ref _nombreEdificio, value);
        }

        private string _descripcionEdificio = string.Empty;
        public string DescripcionEdificio
        {
            get => _descripcionEdificio;
            set => SetProperty(ref _descripcionEdificio, value);
        }

        private bool _estadoEdificio = true;
        public bool EstadoEdificio
        {
            get => _estadoEdificio;
            set => SetProperty(ref _estadoEdificio, value);
        }

        public ObservableCollection<EstadoOpcion> EstadosEdificio { get; } = new()
        {
            new EstadoOpcion("Activo", true),
            new EstadoOpcion("Inactivo", false)
        };

        // =========================================================
        // 2. FORMULARIO PISOS / NIVELES
        // =========================================================
        private string _filtroEdificioPiso = string.Empty;
        public string FiltroEdificioPiso
        {
            get => _filtroEdificioPiso;
            set
            {
                if (SetProperty(ref _filtroEdificioPiso, value))
                {
                    EdificiosParaPisoView.Refresh();
                    var primero = EdificiosParaPisoView.Cast<EdificioVisualItem>().FirstOrDefault();
                    if (primero != null)
                        EdificioSeleccionadoId = primero.EdificioId;
                }
            }
        }

        private int? _edificioSeleccionadoId;
        public int? EdificioSeleccionadoId
        {
            get => _edificioSeleccionadoId;
            set => SetProperty(ref _edificioSeleccionadoId, value);
        }

        private string _nombrePiso = string.Empty;
        public string NombrePiso
        {
            get => _nombrePiso;
            set => SetProperty(ref _nombrePiso, value);
        }

        private string _codigoCortoPiso = string.Empty;
        public string CodigoCortoPiso
        {
            get => _codigoCortoPiso;
            set => SetProperty(ref _codigoCortoPiso, value);
        }

        // =========================================================
        // 3. FORMULARIO LABORATORIOS Y AULAS (ÁREAS)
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
                    var primero = EdificiosFiltradosView.Cast<EdificioVisualItem>().FirstOrDefault();
                    if (primero != null)
                        EdificioAreaSeleccionadoId = primero.EdificioId;
                }
            }
        }

        private int? _edificioAreaSeleccionadoId;
        public int? EdificioAreaSeleccionadoId
        {
            get => _edificioAreaSeleccionadoId;
            set
            {
                if (SetProperty(ref _edificioAreaSeleccionadoId, value))
                {
                    PisosFiltradosView.Refresh();
                    var primerPiso = PisosFiltradosView.Cast<PisoVisualItem>().FirstOrDefault();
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
        // BUSCADORES DE TABLAS
        // =========================================================
        private string _buscarEdificio = string.Empty;
        public string BuscarEdificio
        {
            get => _buscarEdificio;
            set
            {
                if (SetProperty(ref _buscarEdificio, value))
                    EdificiosView.Refresh();
            }
        }

        private string _buscarPiso = string.Empty;
        public string BuscarPiso
        {
            get => _buscarPiso;
            set
            {
                if (SetProperty(ref _buscarPiso, value))
                    PisosView.Refresh();
            }
        }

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

        // =========================================================
        // MENSAJES Y CONTADORES
        // =========================================================
        private string _mensaje = "Cargando infraestructura...";
        public string Mensaje
        {
            get => _mensaje;
            set => SetProperty(ref _mensaje, value);
        }

        public ObservableCollection<EdificioVisualItem> Edificios { get; } = new();
        public ObservableCollection<PisoVisualItem> Pisos { get; } = new();
        public ObservableCollection<AreaVisualItem> Areas { get; } = new();

        public ICollectionView EdificiosView { get; }
        public ICollectionView EdificiosParaPisoView { get; }
        public ICollectionView PisosView { get; }

        public ICollectionView EdificiosFiltradosView { get; }
        public ICollectionView PisosFiltradosView { get; }
        public ICollectionView AreasView { get; }

        public string TotalEdificios => $"{Edificios.Count:00}";
        public string TotalPisos => $"{Pisos.Count:00}";
        public string TotalAreasLabel => $"Total: {Areas.Count} aulas/labs";
        public string PaginacionTexto => $"Mostrando {AreasView.Cast<object>().Count()} de {Areas.Count} registros";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarEdificioCommand { get; }
        public ICommand CancelarEdificioCommand { get; }
        public ICommand EditarEdificioCommand { get; }
        public ICommand EliminarEdificioCommand { get; }

        public ICommand GuardarPisoCommand { get; }
        public ICommand CancelarPisoCommand { get; }
        public ICommand EditarPisoCommand { get; }
        public ICommand EliminarPisoCommand { get; }

        public ICommand GuardarAreaCommand { get; }
        public ICommand CancelarAreaCommand { get; }
        public ICommand EditarAreaCommand { get; }
        public ICommand AlternarEstadoAreaCommand { get; }
        public ICommand ExportarAreasCommand { get; }

        public ICommand ActualizarCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public InfraestructuraViewModel(
            IEdificioDao edificioDao,
            IPisosDao pisosDao,
            IAreaDao areaDao)
        {
            _edificioDao = edificioDao ?? throw new ArgumentNullException(nameof(edificioDao));
            _pisosDao = pisosDao ?? throw new ArgumentNullException(nameof(pisosDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));

            // Vistas de Edificios
            EdificiosView = CollectionViewSource.GetDefaultView(Edificios);
            EdificiosView.Filter = FiltrarEdificios;

            EdificiosParaPisoView = new ListCollectionView(Edificios);
            EdificiosParaPisoView.Filter = item =>
            {
                if (item is not EdificioVisualItem ed) return false;
                if (string.IsNullOrWhiteSpace(FiltroEdificioPiso)) return true;
                return ed.Nombre.Contains(FiltroEdificioPiso.Trim(), StringComparison.OrdinalIgnoreCase);
            };

            EdificiosFiltradosView = new ListCollectionView(Edificios);
            EdificiosFiltradosView.Filter = item =>
            {
                if (item is not EdificioVisualItem ed) return false;
                if (string.IsNullOrWhiteSpace(FiltroEdificioBusqueda)) return true;
                return ed.Nombre.Contains(FiltroEdificioBusqueda.Trim(), StringComparison.OrdinalIgnoreCase);
            };

            // Vistas de Pisos
            PisosView = CollectionViewSource.GetDefaultView(Pisos);
            PisosView.Filter = FiltrarPisos;

            PisosFiltradosView = new ListCollectionView(Pisos);
            PisosFiltradosView.Filter = item =>
            {
                if (item is not PisoVisualItem p) return false;
                if (!EdificioAreaSeleccionadoId.HasValue) return false;
                return p.EdificioId == EdificioAreaSeleccionadoId.Value;
            };

            // Vista de Áreas
            AreasView = CollectionViewSource.GetDefaultView(Areas);
            AreasView.Filter = FiltrarAreas;

            // Comandos Edificios
            GuardarEdificioCommand = new AsyncRelayCommand(_ => GuardarEdificioAsync());
            CancelarEdificioCommand = new RelayCommand(_ => LimpiarFormularioEdificio());
            EditarEdificioCommand = new RelayCommand(p => CargarEdificioParaEdicion(p as EdificioVisualItem));
            EliminarEdificioCommand = new AsyncRelayCommand(p => EliminarEdificioAsync(p as EdificioVisualItem));

            // Comandos Pisos
            GuardarPisoCommand = new AsyncRelayCommand(_ => GuardarPisoAsync());
            CancelarPisoCommand = new RelayCommand(_ => LimpiarFormularioPiso());
            EditarPisoCommand = new RelayCommand(p => CargarPisoParaEdicion(p as PisoVisualItem));
            EliminarPisoCommand = new AsyncRelayCommand(p => EliminarPisoAsync(p as PisoVisualItem));

            // Comandos Áreas
            GuardarAreaCommand = new AsyncRelayCommand(_ => GuardarAreaAsync());
            CancelarAreaCommand = new RelayCommand(_ => LimpiarFormularioArea());
            EditarAreaCommand = new RelayCommand(p => CargarAreaParaEdicion(p as AreaVisualItem));
            AlternarEstadoAreaCommand = new AsyncRelayCommand(p => AlternarEstadoAreaAsync(p as AreaVisualItem));
            ExportarAreasCommand = new RelayCommand(_ =>
                MessageBox.Show("Exportación de espacios en desarrollo.", "Exportar", MessageBoxButton.OK, MessageBoxImage.Information));

            ActualizarCommand = new AsyncRelayCommand(_ => CargarDatosAsync());

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGAR DATOS DESDE API (ORDENADOS POR ID ASCENDENTE)
        // =========================================================
        public async Task CargarDatosAsync()
        {
            Mensaje = "Sincronizando infraestructura...";

            // 1. Edificios
            try
            {
                var edificios = await _edificioDao.ObtenerTodos();
                Edificios.Clear();
                foreach (var edificio in edificios.OrderBy(e => e.EdificioId))
                    Edificios.Add(new EdificioVisualItem(edificio));

                EdificiosView.Refresh();
                EdificiosParaPisoView.Refresh();
                EdificiosFiltradosView.Refresh();
                OnPropertyChanged(nameof(TotalEdificios));

                if ((!EdificioSeleccionadoId.HasValue || EdificioSeleccionadoId.Value <= 0) && Edificios.Count > 0)
                    EdificioSeleccionadoId = Edificios.First().EdificioId;

                if ((!EdificioAreaSeleccionadoId.HasValue || EdificioAreaSeleccionadoId.Value <= 0) && Edificios.Count > 0)
                    EdificioAreaSeleccionadoId = Edificios.First().EdificioId;
            }
            catch (Exception ex)
            {
                Mensaje = $"Error al cargar edificios: {ex.Message}";
            }

            // 2. Pisos
            try
            {
                var pisos = await _pisosDao.ObtenerTodos();
                Pisos.Clear();
                foreach (var piso in pisos.OrderBy(p => p.PisoId))
                {
                    string nombreEdificio = Edificios
                        .FirstOrDefault(e => e.EdificioId == piso.EdificioId)?.Nombre
                        ?? $"Edificio #{piso.EdificioId}";

                    Pisos.Add(new PisoVisualItem(piso, nombreEdificio));
                }

                PisosView.Refresh();
                PisosFiltradosView.Refresh();
                OnPropertyChanged(nameof(TotalPisos));

                if ((!PisoSeleccionadoId.HasValue || PisoSeleccionadoId.Value <= 0) && PisosFiltradosView.Cast<PisoVisualItem>().Any())
                    PisoSeleccionadoId = PisosFiltradosView.Cast<PisoVisualItem>().First().PisoId;
            }
            catch (Exception ex)
            {
                Mensaje = $"Error al cargar pisos: {ex.Message}";
            }

            // 3. Áreas (Laboratorios y Aulas)
            try
            {
                var areasApi = await _areaDao.ObtenerTodos();
                Areas.Clear();
                foreach (var a in areasApi.OrderBy(a => a.AreaId))
                {
                    var piso = Pisos.FirstOrDefault(p => p.PisoId == a.PisoId);
                    string ubicacion = piso != null
                        ? $"{piso.EdificioNombre} - {piso.Nombre}"
                        : $"Piso #{a.PisoId}";

                    int edId = piso?.EdificioId ?? 0;
                    Areas.Add(new AreaVisualItem(a, ubicacion, edId));
                }

                AreasView.Refresh();
                OnPropertyChanged(nameof(TotalAreasLabel));
                OnPropertyChanged(nameof(PaginacionTexto));

                Mensaje = "Infraestructura cargada correctamente.";
            }
            catch (Exception ex)
            {
                Mensaje = $"Error al cargar áreas: {ex.Message}";
            }
        }

        // =========================================================
        // FILTROS DE TABLAS (MUESTRA TODO Y FILTRA AL ESCRIBIR)
        // =========================================================
        private bool FiltrarEdificios(object item)
        {
            if (item is not EdificioVisualItem edificio) return false;
            if (string.IsNullOrWhiteSpace(BuscarEdificio)) return true;

            string texto = BuscarEdificio.Trim();
            return edificio.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || (edificio.Descripcion?.Contains(texto, StringComparison.OrdinalIgnoreCase) ?? false)
                || edificio.EdificioId.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase);
        }

        private bool FiltrarPisos(object item)
        {
            if (item is not PisoVisualItem piso) return false;
            if (string.IsNullOrWhiteSpace(BuscarPiso)) return true;

            string texto = BuscarPiso.Trim();
            return piso.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || piso.EdificioNombre.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || (piso.CodigoCorto?.Contains(texto, StringComparison.OrdinalIgnoreCase) ?? false)
                || piso.PisoId.ToString().Contains(texto, StringComparison.OrdinalIgnoreCase);
        }

        private bool FiltrarAreas(object item)
        {
            if (item is not AreaVisualItem area) return false;
            if (string.IsNullOrWhiteSpace(BuscarArea)) return true;

            string q = BuscarArea.Trim();
            return area.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase)
                || area.CodigoAula.Contains(q, StringComparison.OrdinalIgnoreCase)
                || area.Ubicacion.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // CRUD EDIFICIOS
        // =========================================================
        private async Task GuardarEdificioAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NombreEdificio))
                {
                    MessageBox.Show("Ingrese el nombre del edificio.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var edificio = new Edificio(
                    _edificioIdEdicion,
                    NombreEdificio.Trim(),
                    EstadoEdificio,
                    DescripcionEdificio?.Trim() ?? string.Empty);

                if (_edificioIdEdicion == 0)
                    await _edificioDao.Crear(edificio);
                else
                    await _edificioDao.Actualizar(edificio);

                LimpiarFormularioEdificio();
                await CargarDatosAsync();
                Mensaje = "Edificio guardado correctamente.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar edificio: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarEdificioParaEdicion(EdificioVisualItem? item)
        {
            if (item == null) return;
            _edificioIdEdicion = item.EdificioId;
            NombreEdificio = item.Nombre;
            DescripcionEdificio = item.Descripcion;
            EstadoEdificio = item.Estado;
            Mensaje = $"Editando edificio #{item.EdificioId}.";
        }

        private async Task EliminarEdificioAsync(EdificioVisualItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Deseas eliminar el edificio '{item.Nombre}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _edificioDao.Eliminar(item.EdificioId);
                if (_edificioIdEdicion == item.EdificioId) LimpiarFormularioEdificio();
                await CargarDatosAsync();
                Mensaje = "Edificio eliminado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar edificio: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // CRUD PISOS
        // =========================================================
        private async Task GuardarPisoAsync()
        {
            try
            {
                if (!EdificioSeleccionadoId.HasValue || EdificioSeleccionadoId.Value <= 0)
                {
                    MessageBox.Show("Selecciona un edificio válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombrePiso))
                {
                    MessageBox.Show("Ingresa el nombre del piso.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var piso = new Pisos(
                    _pisoIdEdicion,
                    EdificioSeleccionadoId.Value,
                    NombrePiso.Trim(),
                    CodigoCortoPiso?.Trim() ?? string.Empty);

                if (_pisoIdEdicion == 0)
                    await _pisosDao.Crear(piso);
                else
                    await _pisosDao.Actualizar(piso);

                LimpiarFormularioPiso();
                await CargarDatosAsync();
                Mensaje = "Piso guardado correctamente.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar piso: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CargarPisoParaEdicion(PisoVisualItem? item)
        {
            if (item == null) return;
            _pisoIdEdicion = item.PisoId;
            FiltroEdificioPiso = string.Empty;
            EdificioSeleccionadoId = item.EdificioId;
            NombrePiso = item.Nombre;
            CodigoCortoPiso = item.CodigoCorto;
            Mensaje = $"Editando piso #{item.PisoId}.";
        }

        private async Task EliminarPisoAsync(PisoVisualItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Deseas eliminar el piso '{item.Nombre}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _pisosDao.Eliminar(item.PisoId);
                if (_pisoIdEdicion == item.PisoId) LimpiarFormularioPiso();
                await CargarDatosAsync();
                Mensaje = "Piso eliminado.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar piso: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // CRUD LABORATORIOS Y AULAS (ÁREAS)
        // =========================================================
        private async Task GuardarAreaAsync()
        {
            try
            {
                if (!PisoSeleccionadoId.HasValue || PisoSeleccionadoId.Value <= 0)
                {
                    MessageBox.Show("Selecciona un Edificio y un Piso válido.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(NombreArea) || string.IsNullOrWhiteSpace(CodigoAula))
                {
                    MessageBox.Show("El Nombre del Área y el Código son obligatorios.", "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                int.TryParse(CapacidadTexto, out int capacidad);
                if (capacidad <= 0)
                {
                    MessageBox.Show(
                        "La capacidad máxima debe ser mayor a cero.",
                        "Validación",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                var area = new Area(
                    _areaIdEdicion,
                    PisoSeleccionadoId.Value,
                    NombreArea.Trim(),
                    capacidad,
                    EstadoArea,
                    CodigoAula.Trim().ToUpper());

                if (_areaIdEdicion == 0)
                {
                    await _areaDao.Crear(area);
                    MessageBox.Show("Espacio registrado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _areaDao.Actualizar(area);
                    MessageBox.Show("Espacio actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                LimpiarFormularioArea();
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

        private void CargarAreaParaEdicion(AreaVisualItem? item)
        {
            if (item == null) return;

            _areaIdEdicion = item.AreaId;
            FiltroEdificioBusqueda = string.Empty;

            if (item.EdificioId > 0)
                EdificioAreaSeleccionadoId = item.EdificioId;

            PisoSeleccionadoId = item.PisoId;
            NombreArea = item.Nombre;
            CodigoAula = item.CodigoAula;
            CapacidadTexto = item.CapacidadMaxima.ToString();
            EstadoArea = item.Estado;
        }

        private async Task AlternarEstadoAreaAsync(AreaVisualItem? item)
        {
            if (item == null) return;

            try
            {
                var a = item.Entidad;
                var actualizada = new Area(
                    a.AreaId,
                    a.PisoId,
                    a.Nombre,
                    a.CapacidadMaxima,
                    !a.Estado,
                    a.CodigoAula);

                await _areaDao.Actualizar(actualizada);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cambiar el estado: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // =========================================================
        // LIMPIAR FORMULARIOS
        // =========================================================
        private void LimpiarFormularioEdificio()
        {
            _edificioIdEdicion = 0;
            NombreEdificio = string.Empty;
            DescripcionEdificio = string.Empty;
            EstadoEdificio = true;
        }

        private void LimpiarFormularioPiso()
        {
            _pisoIdEdicion = 0;
            FiltroEdificioPiso = string.Empty;
            EdificioSeleccionadoId = Edificios.FirstOrDefault()?.EdificioId;
            NombrePiso = string.Empty;
            CodigoCortoPiso = string.Empty;
        }

        private void LimpiarFormularioArea()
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
        public sealed class EstadoOpcion
        {
            public string Texto { get; }
            public bool Valor { get; }
            public EstadoOpcion(string texto, bool valor) { Texto = texto; Valor = valor; }
            public override string ToString() => Texto;
        }

        public sealed class EdificioVisualItem
        {
            public Edificio Entidad { get; }
            public int EdificioId => Entidad.EdificioId;
            public string Nombre => Entidad.Nombre;
            public string Descripcion => Entidad.Descripcion;
            public bool Estado => Entidad.Estado;
            public string EstadoTexto => Entidad.Estado ? "Activo" : "Inactivo";
            public EdificioVisualItem(Edificio entidad) => Entidad = entidad;
            public override string ToString() => Nombre;
        }

        public sealed class PisoVisualItem
        {
            public Pisos Entidad { get; }
            public int PisoId => Entidad.PisoId;
            public int EdificioId => Entidad.EdificioId;
            public string EdificioNombre { get; }
            public string Nombre => Entidad.Nombre;
            public string CodigoCorto => Entidad.CodigoCorto;
            public string EstadoTexto => "Activo";
            public PisoVisualItem(Pisos entidad, string edificioNombre)
            {
                Entidad = entidad;
                EdificioNombre = edificioNombre;
            }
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