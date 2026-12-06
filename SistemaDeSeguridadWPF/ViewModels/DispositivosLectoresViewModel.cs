using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class DispositivosLectoresViewModel : ViewModelBase
    {
        private readonly ILectoresDao _lectoresDao;
        private readonly IEdificioDao _edificiosDao;
        private readonly IPisosDao _pisosDao;
        private readonly IAreaDao _areasDao;

        private List<Edificio> _edificios = new();
        private List<Pisos> _pisos = new();
        private List<Area> _areas = new();
        private List<Lector> _lectores = new();

        private Lector? _lectorEnEdicion;
        private bool _actualizandoCombos;

        // =========================================================
        // ESTADO DE CARGA Y TEXTOS DINÁMICOS
        // =========================================================
        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set
            {
                if (SetProperty(ref _cargando, value))
                    OnPropertyChanged(nameof(PuedeGuardar));
            }
        }

        public bool PuedeGuardar => !Cargando;

        private string _textoBotonGuardar = "▣  Registrar Lector";
        public string TextoBotonGuardar
        {
            get => _textoBotonGuardar;
            set => SetProperty(ref _textoBotonGuardar, value);
        }

        private string _resumenLectoresTexto = "Mostrando 0 de 0 lectores";
        public string ResumenLectoresTexto
        {
            get => _resumenLectoresTexto;
            set => SetProperty(ref _resumenLectoresTexto, value);
        }

        public string TotalLectoresTexto => $"Total: {_lectores.Count} lectores registrados";

        // =========================================================
        // FORMULARIO: IDENTIFICACIÓN Y RED
        // =========================================================
        private string _codigoLector = string.Empty;
        public string CodigoLector
        {
            get => _codigoLector;
            set => SetProperty(ref _codigoLector, value);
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

        // =========================================================
        // FORMULARIO: BUSCADOR Y UBICACIÓN EN CASCADA
        // =========================================================
        private string _filtroUbicacionTexto = string.Empty;
        public string FiltroUbicacionTexto
        {
            get => _filtroUbicacionTexto;
            set
            {
                if (SetProperty(ref _filtroUbicacionTexto, value) && !_actualizandoCombos)
                    AplicarFiltroUbicacion(value);
            }
        }

        public ObservableCollection<ComboOpcion> EdificiosOpciones { get; } = new();
        public ObservableCollection<ComboOpcion> PisosOpciones { get; } = new();
        public ObservableCollection<ComboOpcion> AulasOpciones { get; } = new();

        private int? _edificioSeleccionadoId;
        public int? EdificioSeleccionadoId
        {
            get => _edificioSeleccionadoId;
            set
            {
                if (SetProperty(ref _edificioSeleccionadoId, value) && !_actualizandoCombos)
                    FiltrarPisosPorEdificio(value);
            }
        }

        private int? _pisoSeleccionadoId;
        public int? PisoSeleccionadoId
        {
            get => _pisoSeleccionadoId;
            set
            {
                if (SetProperty(ref _pisoSeleccionadoId, value) && !_actualizandoCombos)
                    FiltrarAulasPorPiso(value);
            }
        }

        private int? _aulaSeleccionadaId;
        public int? AulaSeleccionadaId
        {
            get => _aulaSeleccionadaId;
            set => SetProperty(ref _aulaSeleccionadaId, value);
        }

        public bool HayPisosDisponibles => PisosOpciones.Count > 0;
        public bool HayAulasDisponibles => AulasOpciones.Count > 0;

        // =========================================================
        // FORMULARIO: TIPO DE MARCACIÓN Y ESTADO (COMBOBOX)
        // =========================================================
        public List<string> TiposAccesoOpciones { get; } = new()
        {
            "Entrada",
            "Salida",
            "Bidireccional"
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

        // =========================================================
        // TABLA Y BUSCADOR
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
                    ActualizarResumen();
                }
            }
        }

        public ObservableCollection<LectorFila> LectoresFilas { get; } = new();
        public ICollectionView LectoresView { get; }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarLectorCommand { get; }
        public ICommand CancelarLectorCommand { get; }
        public ICommand EditarLectorCommand { get; }
        public ICommand AlternarEstadoLectorCommand { get; }
        public ICommand EliminarLectorCommand { get; }
        public ICommand ActualizarListaCommand { get; }

        // =========================================================
        // CONSTRUCTOR
        // =========================================================
        public DispositivosLectoresViewModel(
            ILectoresDao lectoresDao,
            IEdificioDao edificiosDao,
            IPisosDao pisosDao,
            IAreaDao areasDao)
        {
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));
            _edificiosDao = edificiosDao ?? throw new ArgumentNullException(nameof(edificiosDao));
            _pisosDao = pisosDao ?? throw new ArgumentNullException(nameof(pisosDao));
            _areasDao = areasDao ?? throw new ArgumentNullException(nameof(areasDao));

            LectoresView = CollectionViewSource.GetDefaultView(LectoresFilas);
            LectoresView.Filter = FiltrarLectores;
            LectoresView.SortDescriptions.Clear();
            LectoresView.SortDescriptions.Add(new SortDescription(nameof(LectorFila.LectorId), ListSortDirection.Ascending));

            GuardarLectorCommand = new AsyncRelayCommand(_ => GuardarLectorAsync());
            CancelarLectorCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarLectorCommand = new RelayCommand(p => CargarParaEdicion(p as LectorFila));
            AlternarEstadoLectorCommand = new AsyncRelayCommand(p => AlternarEstadoLectorAsync(p as LectorFila));
            EliminarLectorCommand = new AsyncRelayCommand(p => EliminarLectorAsync(p as LectorFila));
            ActualizarListaCommand = new AsyncRelayCommand(_ => ActualizarSoloLectoresAsync());

            _ = CargarDatosAsync();
        }

        // =========================================================
        // CARGA INICIAL EN PARALELO
        // =========================================================
        public async Task CargarDatosAsync()
        {
            if (Cargando) return;
            Cargando = true;

            try
            {
                var edificiosTask = _edificiosDao.ObtenerTodos();
                var pisosTask = _pisosDao.ObtenerTodos();
                var areasTask = _areasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();

                await Task.WhenAll(edificiosTask, pisosTask, areasTask, lectoresTask);

                _edificios = await edificiosTask ?? new List<Edificio>();
                _pisos = await pisosTask ?? new List<Pisos>();
                _areas = await areasTask ?? new List<Area>();
                _lectores = await lectoresTask ?? new List<Lector>();

                _actualizandoCombos = true;
                try
                {
                    CargarTodosLosEdificiosActivos();
                    LimpiarFormulario();
                }
                finally
                {
                    _actualizandoCombos = false;
                }

                ConstruirTabla();
            }
            catch (Exception ex)
            {
                MostrarError("No fue posible consultar los lectores y ubicaciones.", ex);
                ResumenLectoresTexto = "No se pudieron cargar los registros.";
            }
            finally
            {
                Cargando = false;
            }
        }

        private async Task ActualizarSoloLectoresAsync()
        {
            if (Cargando) return;
            Cargando = true;

            try
            {
                _lectores = await _lectoresDao.ObtenerTodos() ?? new List<Lector>();
                ConstruirTabla();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo actualizar la lista.", ex);
            }
            finally
            {
                Cargando = false;
            }
        }

        // =========================================================
        // FILTRO RÁPIDO Y CASCADA (EDIFICIO -> PISO -> AULA)
        // =========================================================
        private void CargarTodosLosEdificiosActivos()
        {
            EdificiosOpciones.Clear();
            foreach (var ed in _edificios.Where(e => e.Estado).OrderBy(e => e.Nombre))
                EdificiosOpciones.Add(new ComboOpcion(ed.EdificioId, ed.Nombre));
        }

        private void AplicarFiltroUbicacion(string texto)
        {
            string q = (texto ?? string.Empty).Trim();

            _actualizandoCombos = true;
            try
            {
                if (string.IsNullOrWhiteSpace(q))
                {
                    CargarTodosLosEdificiosActivos();
                    EdificioSeleccionadoId = null;
                    PisoSeleccionadoId = null;
                    AulaSeleccionadaId = null;
                    PisosOpciones.Clear();
                    AulasOpciones.Clear();
                    OnPropertyChanged(nameof(HayPisosDisponibles));
                    OnPropertyChanged(nameof(HayAulasDisponibles));
                    return;
                }

                // 1. Buscar coincidencia directa en Aulas/Laboratorios activos
                var aulaMatch = _areas.FirstOrDefault(a =>
                    a.Estado &&
                    (Contiene(a.Nombre, q) || Contiene(a.CodigoAula, q)));

                if (aulaMatch != null)
                {
                    var pisoMatch = _pisos.FirstOrDefault(p => p.PisoId == aulaMatch.PisoId);
                    var edMatch = pisoMatch == null
                        ? null
                        : _edificios.FirstOrDefault(e => e.Estado && e.EdificioId == pisoMatch.EdificioId);

                    if (edMatch != null && pisoMatch != null)
                    {
                        CargarTodosLosEdificiosActivos();
                        EdificioSeleccionadoId = edMatch.EdificioId;
                        PoblarPisos(edMatch.EdificioId);
                        PisoSeleccionadoId = pisoMatch.PisoId;
                        PoblarAulas(pisoMatch.PisoId, q);
                        AulaSeleccionadaId = aulaMatch.AreaId;
                        return;
                    }
                }

                // 2. Buscar coincidencia en Pisos
                var pisoDirecto = _pisos.FirstOrDefault(p =>
                    Contiene(p.Nombre, q) || Contiene(p.CodigoCorto, q));

                if (pisoDirecto != null)
                {
                    var edMatch = _edificios.FirstOrDefault(e => e.Estado && e.EdificioId == pisoDirecto.EdificioId);
                    if (edMatch != null)
                    {
                        CargarTodosLosEdificiosActivos();
                        EdificioSeleccionadoId = edMatch.EdificioId;
                        PoblarPisos(edMatch.EdificioId, q);
                        PisoSeleccionadoId = pisoDirecto.PisoId;
                        PoblarAulas(pisoDirecto.PisoId);
                        AulaSeleccionadaId = AulasOpciones.FirstOrDefault()?.Id;
                        return;
                    }
                }

                // 3. Filtrar Edificios por nombre
                var edificiosFiltrados = _edificios
                    .Where(e => e.Estado && Contiene(e.Nombre, q))
                    .OrderBy(e => e.Nombre)
                    .ToList();

                EdificiosOpciones.Clear();
                foreach (var ed in edificiosFiltrados)
                    EdificiosOpciones.Add(new ComboOpcion(ed.EdificioId, ed.Nombre));

                var primerEd = EdificiosOpciones.FirstOrDefault();
                EdificioSeleccionadoId = primerEd?.Id;

                if (primerEd != null)
                {
                    PoblarPisos(primerEd.Id);
                    var primerPiso = PisosOpciones.FirstOrDefault();
                    PisoSeleccionadoId = primerPiso?.Id;
                    if (primerPiso != null)
                    {
                        PoblarAulas(primerPiso.Id);
                        AulaSeleccionadaId = AulasOpciones.FirstOrDefault()?.Id;
                    }
                    else
                    {
                        AulasOpciones.Clear();
                        AulaSeleccionadaId = null;
                    }
                }
                else
                {
                    PisosOpciones.Clear();
                    AulasOpciones.Clear();
                    PisoSeleccionadoId = null;
                    AulaSeleccionadaId = null;
                }

                OnPropertyChanged(nameof(HayPisosDisponibles));
                OnPropertyChanged(nameof(HayAulasDisponibles));
            }
            finally
            {
                _actualizandoCombos = false;
            }
        }

        private void FiltrarPisosPorEdificio(int? edificioId)
        {
            PisoSeleccionadoId = null;
            AulaSeleccionadaId = null;
            PisosOpciones.Clear();
            AulasOpciones.Clear();

            if (edificioId.HasValue)
                PoblarPisos(edificioId.Value);

            OnPropertyChanged(nameof(HayPisosDisponibles));
            OnPropertyChanged(nameof(HayAulasDisponibles));
        }

        private void FiltrarAulasPorPiso(int? pisoId)
        {
            AulaSeleccionadaId = null;
            AulasOpciones.Clear();

            if (pisoId.HasValue)
                PoblarAulas(pisoId.Value);

            OnPropertyChanged(nameof(HayAulasDisponibles));
        }

        private void PoblarPisos(int edificioId, string? filtroPiso = null)
        {
            PisosOpciones.Clear();
            var pisosFiltrados = _pisos
                .Where(p => p.EdificioId == edificioId &&
                            (string.IsNullOrWhiteSpace(filtroPiso) ||
                             Contiene(p.Nombre, filtroPiso) ||
                             Contiene(p.CodigoCorto, filtroPiso)))
                .OrderBy(p => p.Nombre);

            foreach (var p in pisosFiltrados)
            {
                string texto = string.IsNullOrWhiteSpace(p.CodigoCorto)
                    ? p.Nombre
                    : $"{p.Nombre} ({p.CodigoCorto})";
                PisosOpciones.Add(new ComboOpcion(p.PisoId, texto));
            }

            OnPropertyChanged(nameof(HayPisosDisponibles));
        }

        private void PoblarAulas(int pisoId, string? filtroAula = null)
        {
            AulasOpciones.Clear();
            var areasFiltradas = _areas
                .Where(a => a.PisoId == pisoId &&
                            a.Estado &&
                            (string.IsNullOrWhiteSpace(filtroAula) ||
                             Contiene(a.Nombre, filtroAula) ||
                             Contiene(a.CodigoAula, filtroAula)))
                .OrderBy(a => a.Nombre);

            foreach (var a in areasFiltradas)
            {
                string texto = string.IsNullOrWhiteSpace(a.CodigoAula)
                    ? a.Nombre
                    : $"{a.CodigoAula} - {a.Nombre}";
                AulasOpciones.Add(new ComboOpcion(a.AreaId, texto));
            }

            OnPropertyChanged(nameof(HayAulasDisponibles));
        }

        // =========================================================
        // GUARDAR (CREAR / ACTUALIZAR)
        // =========================================================
        private async Task GuardarLectorAsync()
        {
            if (Cargando) return;

            string codigo = (CodigoLector ?? string.Empty).Trim();
            string ip = (DireccionIP ?? string.Empty).Trim();
            string mac = (DireccionMAC ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(codigo))
            {
                Avisar("Ingrese el código del lector.");
                return;
            }

            if (!EdificioSeleccionadoId.HasValue ||
                !PisoSeleccionadoId.HasValue ||
                !AulaSeleccionadaId.HasValue)
            {
                Avisar("Seleccione edificio, piso y aula o laboratorio.");
                return;
            }

            if (!IPAddress.TryParse(ip, out _))
            {
                Avisar("Ingrese una dirección IP válida.");
                return;
            }

            if (!string.IsNullOrEmpty(mac))
            {
                string macNormalizada = mac.Replace(":", "").Replace("-", "");
                bool macValida = macNormalizada.Length == 12 &&
                                 PhysicalAddress.TryParse(macNormalizada, out _);

                if (!macValida)
                {
                    Avisar("Ingrese una MAC válida.\nEjemplo: AA:BB:CC:DD:EE:FF");
                    return;
                }
            }

            int idActual = _lectorEnEdicion?.LectorId ?? 0;
            bool codigoExiste = _lectores.Any(l =>
                l.LectorId != idActual &&
                string.Equals(l.Codigo, codigo, StringComparison.OrdinalIgnoreCase));

            if (codigoExiste)
            {
                Avisar("Ya existe un lector registrado con ese código.");
                return;
            }

            string tipoAcceso = string.IsNullOrWhiteSpace(TipoAccesoSeleccionado)
                ? "Entrada"
                : TipoAccesoSeleccionado;

            bool esEdicion = _lectorEnEdicion != null;

            try
            {
                Cargando = true;

                var lector = new Lector(
                    idActual,
                    AulaSeleccionadaId.Value,
                    codigo,
                    ip,
                    mac,
                    tipoAcceso,
                    EstadoLector,
                    _lectorEnEdicion?.UltimoPing ?? DateTime.Now
                );

                int resultado = esEdicion
                    ? await _lectoresDao.Actualizar(lector)
                    : await _lectoresDao.Crear(lector);

                if (resultado <= 0)
                    throw new InvalidOperationException("El DAO no confirmó la operación.");

                _lectores = await _lectoresDao.ObtenerTodos() ?? new List<Lector>();
                ConstruirTabla();
                LimpiarFormulario();

                MessageBox.Show(
                    esEdicion ? "Lector actualizado correctamente." : "Lector registrado correctamente.",
                    "UEB SECURITY",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar el lector.", ex);
            }
            finally
            {
                Cargando = false;
            }
        }

        // =========================================================
        // CONSTRUIR TABLA Y BUSCADOR
        // =========================================================
        private void ConstruirTabla()
        {
            LectoresFilas.Clear();

            foreach (var lector in _lectores.OrderBy(l => l.LectorId))
            {
                var area = _areas.FirstOrDefault(a => a.AreaId == lector.AreaId);
                var piso = area == null ? null : _pisos.FirstOrDefault(p => p.PisoId == area.PisoId);
                var edificio = piso == null ? null : _edificios.FirstOrDefault(ed => ed.EdificioId == piso.EdificioId);

                string nombreAula = area == null
                    ? "Área no encontrada"
                    : string.IsNullOrWhiteSpace(area.CodigoAula)
                        ? area.Nombre
                        : $"{area.CodigoAula} - {area.Nombre}";

                LectoresFilas.Add(new LectorFila
                {
                    Entidad = lector,
                    LectorId = lector.LectorId,
                    Codigo = lector.Codigo,
                    Edificio = edificio?.Nombre ?? "Sin edificio",
                    Piso = piso?.Nombre ?? "Sin piso",
                    Aula = nombreAula,
                    DireccionIP = lector.Ip,
                    DireccionMAC = lector.Mac,
                    TipoAcceso = lector.TipoAcceso,
                    EstadoActivo = lector.Estado
                });
            }

            LectoresView.Refresh();
            OnPropertyChanged(nameof(TotalLectoresTexto));
            ActualizarResumen();
        }

        private bool FiltrarLectores(object item)
        {
            if (item is not LectorFila f) return false;
            if (string.IsNullOrWhiteSpace(BuscarLector)) return true;

            string q = BuscarLector.Trim();
            return Contiene(f.Codigo, q) ||
                   Contiene(f.Edificio, q) ||
                   Contiene(f.Piso, q) ||
                   Contiene(f.Aula, q) ||
                   Contiene(f.DireccionIP, q) ||
                   Contiene(f.DireccionMAC, q) ||
                   Contiene(f.TipoAcceso, q);
        }

        private void ActualizarResumen()
        {
            int visibles = LectoresView.Cast<object>().Count();
            ResumenLectoresTexto = $"Mostrando {visibles} de {LectoresFilas.Count} lectores";
        }

        private static bool Contiene(string? origen, string filtro)
        {
            return (origen ?? string.Empty).IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // =========================================================
        // EDITAR, ALTERNAR ESTADO Y ELIMINAR
        // =========================================================
        private void CargarParaEdicion(LectorFila? fila)
        {
            if (fila == null) return;

            var lector = fila.Entidad;
            var area = _areas.FirstOrDefault(a => a.AreaId == lector.AreaId);
            var piso = area == null ? null : _pisos.FirstOrDefault(p => p.PisoId == area.PisoId);

            if (area == null ||
                piso == null ||
                !_edificios.Any(ed => ed.EdificioId == piso.EdificioId && ed.Estado))
            {
                Avisar("La ubicación del lector ya no está disponible.");
                return;
            }

            _lectorEnEdicion = lector;

            CodigoLector = lector.Codigo;
            DireccionIP = lector.Ip;
            DireccionMAC = lector.Mac;
            EstadoLector = lector.Estado;

            TipoAccesoSeleccionado = TiposAccesoOpciones.FirstOrDefault(t =>
                string.Equals(t, lector.TipoAcceso, StringComparison.OrdinalIgnoreCase)) ?? "Entrada";

            _actualizandoCombos = true;
            try
            {
                FiltroUbicacionTexto = string.Empty;
                CargarTodosLosEdificiosActivos();
                EdificioSeleccionadoId = piso.EdificioId;
                PoblarPisos(piso.EdificioId);
                PisoSeleccionadoId = piso.PisoId;
                PoblarAulas(piso.PisoId);
                AulaSeleccionadaId = area.AreaId;
            }
            finally
            {
                _actualizandoCombos = false;
            }

            TextoBotonGuardar = "Actualizar Lector";
        }

        private async Task AlternarEstadoLectorAsync(LectorFila? fila)
        {
            if (Cargando || fila == null) return;

            var lector = fila.Entidad;
            bool nuevoEstado = !lector.Estado;

            try
            {
                Cargando = true;

                var actualizado = new Lector(
                    lector.LectorId,
                    lector.AreaId,
                    lector.Codigo,
                    lector.Ip,
                    lector.Mac,
                    lector.TipoAcceso,
                    nuevoEstado,
                    lector.UltimoPing
                );

                int resultado = await _lectoresDao.Actualizar(actualizado);
                if (resultado <= 0)
                    throw new InvalidOperationException("El DAO no confirmó la actualización.");

                _lectores = await _lectoresDao.ObtenerTodos() ?? new List<Lector>();
                ConstruirTabla();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo cambiar el estado del lector.", ex);
            }
            finally
            {
                Cargando = false;
            }
        }

        private async Task EliminarLectorAsync(LectorFila? fila)
        {
            if (Cargando || fila == null) return;

            var lector = fila.Entidad;
            var confirmar = MessageBox.Show(
                $"¿Está seguro de eliminar el lector \"{lector.Codigo}\" (ID: {lector.LectorId})?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmar != MessageBoxResult.Yes) return;

            try
            {
                Cargando = true;

                await _lectoresDao.Eliminar(lector.LectorId);

                if (_lectorEnEdicion?.LectorId == lector.LectorId)
                    LimpiarFormulario();

                _lectores = await _lectoresDao.ObtenerTodos() ?? new List<Lector>();
                ConstruirTabla();

                MessageBox.Show(
                    "Lector eliminado correctamente.",
                    "UEB SECURITY",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar el lector.", ex);
            }
            finally
            {
                Cargando = false;
            }
        }

        private void LimpiarFormulario()
        {
            _lectorEnEdicion = null;

            CodigoLector = string.Empty;
            DireccionIP = string.Empty;
            DireccionMAC = string.Empty;

            _actualizandoCombos = true;
            try
            {
                FiltroUbicacionTexto = string.Empty;
                CargarTodosLosEdificiosActivos();
                EdificioSeleccionadoId = null;
                PisoSeleccionadoId = null;
                AulaSeleccionadaId = null;

                PisosOpciones.Clear();
                AulasOpciones.Clear();
            }
            finally
            {
                _actualizandoCombos = false;
            }

            OnPropertyChanged(nameof(HayPisosDisponibles));
            OnPropertyChanged(nameof(HayAulasDisponibles));

            TipoAccesoSeleccionado = "Entrada";
            EstadoLector = true;

            TextoBotonGuardar = "▣  Registrar Lector";
        }

        private static void Avisar(string mensaje)
        {
            MessageBox.Show(mensaje, "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private static void MostrarError(string mensaje, Exception ex)
        {
            MessageBox.Show($"{mensaje}\n\n{ex.Message}", "UEB SECURITY", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        // =========================================================
        // CLASES AUXILIARES
        // =========================================================
        public sealed class ComboOpcion
        {
            public int Id { get; }
            public string Texto { get; }

            public ComboOpcion(int id, string texto)
            {
                Id = id;
                Texto = texto;
            }

            public override string ToString() => Texto;
        }

        public sealed class LectorFila
        {
            public Lector Entidad { get; set; } = null!;
            public int LectorId { get; set; }
            public string Codigo { get; set; } = string.Empty;
            public string Edificio { get; set; } = string.Empty;
            public string Piso { get; set; } = string.Empty;
            public string Aula { get; set; } = string.Empty;
            public string DireccionIP { get; set; } = string.Empty;
            public string DireccionMAC { get; set; } = string.Empty;
            public string TipoAcceso { get; set; } = string.Empty;
            public bool EstadoActivo { get; set; }
        }
    }
}