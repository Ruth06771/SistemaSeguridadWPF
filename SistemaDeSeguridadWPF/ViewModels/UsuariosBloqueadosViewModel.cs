using CD.Repositories;
using CN.Entidades;
using CN.Interfaces;
using Microsoft.Win32;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class UsuariosBloqueadosViewModel : ViewModelBase
    {
        private readonly IBloqueadosDao _bloqueadosDao;
        private readonly IPersonasDao _personasDao;

        private List<BloqueadoGridItem> _todosLosBloqueados = new();
        private List<PersonaBloqueoOpcion> _todasLasPersonas = new();
        private bool _actualizandoDesdeSeleccion;

        public ObservableCollection<BloqueadoGridItem> ListaBloqueados { get; } = new();
        public ObservableCollection<PersonaBloqueoOpcion> PersonasFiltradas { get; } = new();

        public ObservableCollection<string> OpcionesTipoFiltro { get; } =
            new() { "Todos los tipos", "Temporal", "Indefinido" };

        public ObservableCollection<string> OpcionesEstadoFiltro { get; } =
            new() { "Estado: Activo", "Todos los estados", "Levantado" };

        public ObservableCollection<string> OpcionesTipoModal { get; } =
            new() { "Temporal", "Indefinido" };

        // =========================================================
        // 4 TARJETAS KPI SUPERIORES
        // =========================================================
        private int _bloqueosActivosCount;
        public int BloqueosActivosCount
        {
            get => _bloqueosActivosCount;
            set => SetProperty(ref _bloqueosActivosCount, value);
        }

        private int _bloqueosTemporalesCount;
        public int BloqueosTemporalesCount
        {
            get => _bloqueosTemporalesCount;
            set => SetProperty(ref _bloqueosTemporalesCount, value);
        }

        private int _bloqueosIndefinidosCount;
        public int BloqueosIndefinidosCount
        {
            get => _bloqueosIndefinidosCount;
            set => SetProperty(ref _bloqueosIndefinidosCount, value);
        }

        private int _sancionesLevantadasCount;
        public int SancionesLevantadasCount
        {
            get => _sancionesLevantadasCount;
            set => SetProperty(ref _sancionesLevantadasCount, value);
        }

        // =========================================================
        // FILTROS Y BÚSQUEDA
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

        private string _filtroTipoBloqueo = "Todos los tipos";
        public string FiltroTipoBloqueo
        {
            get => _filtroTipoBloqueo;
            set
            {
                if (SetProperty(ref _filtroTipoBloqueo, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private string _filtroEstadoBloqueo = "Estado: Activo";
        public string FiltroEstadoBloqueo
        {
            get => _filtroEstadoBloqueo;
            set
            {
                if (SetProperty(ref _filtroEstadoBloqueo, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        // =========================================================
        // PAGINACIÓN Y TELEMETRÍA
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

        private int _totalRegistros;
        public int TotalRegistros
        {
            get => _totalRegistros;
            set => SetProperty(ref _totalRegistros, value);
        }

        private string _estadoClusterSql = "Cluster PostgreSQL [Sincronizando...]";
        public string EstadoClusterSql
        {
            get => _estadoClusterSql;
            set => SetProperty(ref _estadoClusterSql, value);
        }

        private bool _mostrarToastSincronizacion = true;
        public bool MostrarToastSincronizacion
        {
            get => _mostrarToastSincronizacion;
            set => SetProperty(ref _mostrarToastSincronizacion, value);
        }

        private string _mensajeToastSincronizacion = "Sincronizando directivas con dbo.TblBloqueados...";
        public string MensajeToastSincronizacion
        {
            get => _mensajeToastSincronizacion;
            set => SetProperty(ref _mensajeToastSincronizacion, value);
        }

        // =========================================================
        // MODAL "+ NUEVO BLOQUEO"
        // =========================================================
        private bool _mostrarModalNuevoBloqueo;
        public bool MostrarModalNuevoBloqueo
        {
            get => _mostrarModalNuevoBloqueo;
            set => SetProperty(ref _mostrarModalNuevoBloqueo, value);
        }

        private PersonaBloqueoOpcion? _personaModalSeleccionada;
        public PersonaBloqueoOpcion? PersonaModalSeleccionada
        {
            get => _personaModalSeleccionada;
            set
            {
                if (SetProperty(ref _personaModalSeleccionada, value) && value != null)
                {
                    _actualizandoDesdeSeleccion = true;
                    TextoFiltroPersonaModal = value.TextoDisplay;
                    _actualizandoDesdeSeleccion = false;
                }
            }
        }

        private string _textoFiltroPersonaModal = string.Empty;
        public string TextoFiltroPersonaModal
        {
            get => _textoFiltroPersonaModal;
            set
            {
                if (SetProperty(ref _textoFiltroPersonaModal, value) && !_actualizandoDesdeSeleccion)
                {
                    FiltrarPersonasModal(value);
                }
            }
        }

        private string _tipoModalSeleccionado = "Temporal";
        public string TipoModalSeleccionado
        {
            get => _tipoModalSeleccionado;
            set
            {
                if (SetProperty(ref _tipoModalSeleccionado, value))
                {
                    OnPropertyChanged(nameof(EsBloqueoTemporalModal));
                }
            }
        }

        public bool EsBloqueoTemporalModal =>
            TipoModalSeleccionado.Equals("Temporal", StringComparison.OrdinalIgnoreCase);

        private DateTime? _fechaFinModal = DateTime.Today.AddDays(7);
        public DateTime? FechaFinModal
        {
            get => _fechaFinModal;
            set => SetProperty(ref _fechaFinModal, value);
        }

        private string _motivoModal = string.Empty;
        public string MotivoModal
        {
            get => _motivoModal;
            set => SetProperty(ref _motivoModal, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand ExportarListaCommand { get; }
        public ICommand NuevoBloqueoCommand { get; }
        public ICommand CerrarModalNuevoBloqueoCommand { get; }
        public ICommand GuardarNuevoBloqueoCommand { get; }
        public ICommand VerDetalleCommand { get; }
        public ICommand LevantarBloqueoCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }
        public ICommand IrPaginaCommand { get; }

        public UsuariosBloqueadosViewModel()
            : this(new BloqueadosApiDao(), new PersonasApiDao())
        {
        }

        public UsuariosBloqueadosViewModel(
            IBloqueadosDao bloqueadosDao,
            IPersonasDao personasDao)
        {
            _bloqueadosDao = bloqueadosDao ?? throw new ArgumentNullException(nameof(bloqueadosDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));

            ExportarListaCommand = new RelayCommand(_ => ExportarCsv());
            NuevoBloqueoCommand = new RelayCommand(_ => AbrirModalNuevoBloqueo());
            CerrarModalNuevoBloqueoCommand = new RelayCommand(_ => MostrarModalNuevoBloqueo = false);
            GuardarNuevoBloqueoCommand = new AsyncRelayCommand(_ => GuardarBloqueoAsync());
            VerDetalleCommand = new RelayCommand(p => MostrarDetalle(p as BloqueadoGridItem));
            LevantarBloqueoCommand = new AsyncRelayCommand(p => LevantarOReactivarBloqueoAsync(p as BloqueadoGridItem));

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
        }

        // =========================================================
        // CARGA DE DATOS DESDE API (TblBloqueados + TblPersonas)
        // =========================================================
        public async Task CargarDatosAsync()
        {
            var inicioMs = DateTime.UtcNow;
            try
            {
                var bloqueadosTask = _bloqueadosDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();

                await Task.WhenAll(bloqueadosTask, personasTask);

                var bloqueados = bloqueadosTask.Result ?? new List<Bloqueados>();
                var personas = personasTask.Result ?? new List<Persona>();

                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);

                _todasLasPersonas = personas
                    .OrderBy(p => p.Nombre)
                    .Select(p =>
                    {
                        string full = $"{p.Nombre} {p.Apellidos}".Trim();
                        string ci = string.IsNullOrWhiteSpace(p.NumeroCarnet) ? "S/N" : p.NumeroCarnet;
                        return new PersonaBloqueoOpcion(
                            p.PersonaId,
                            full,
                            ci,
                            $"{full} • CI: {ci} ({p.TipoPersona})");
                    })
                    .ToList();

                FiltrarPersonasModal(string.Empty);

                _todosLosBloqueados = bloqueados
                    .OrderByDescending(b => b.Estado)
                    .ThenByDescending(b => b.FechaInicio)
                    .Select(b =>
                    {
                        string nombre = $"Persona #{b.PersonaId}";
                        string documento = "-";
                        string rfid = "Sin RFID";

                        if (mapaPersonas.TryGetValue(b.PersonaId, out var per))
                        {
                            nombre = $"{per.Nombre} {per.Apellidos}".Trim();
                            documento = string.IsNullOrWhiteSpace(per.NumeroCarnet) ? "-" : per.NumeroCarnet;
                            rfid = string.IsNullOrWhiteSpace(per.TarjetaUid) ? "Sin RFID" : per.TarjetaUid;
                        }

                        bool esTemporal = b.FechaFin != default && b.FechaFin.Year < 2099;
                        string tipoTexto = esTemporal ? "Temporal" : "Indefinido";
                        string vigenciaTexto = esTemporal
                            ? $"{b.FechaInicio:dd/MM/yy} → {b.FechaFin:dd/MM/yy}"
                            : $"Desde {b.FechaInicio:dd/MM/yy} (Indefinido)";

                        return new BloqueadoGridItem
                        {
                            BloqueadoId = b.BloqueadoId,
                            PersonaId = b.PersonaId,
                            NombreCompleto = $"{nombre}  ({documento})",
                            SoloNombre = nombre,
                            Documento = documento,
                            CodigoRfid = rfid,
                            Motivo = string.IsNullOrWhiteSpace(b.Motivo) ? "-" : b.Motivo,
                            TipoBloqueo = tipoTexto,
                            FechaInicio = b.FechaInicio,
                            FechaFin = b.FechaFin,
                            FechaFinTexto = vigenciaTexto,
                            EstaActivo = b.Estado,
                            Estado = b.Estado ? "ACTIVO" : "LEVANTADO"
                        };
                    })
                    .ToList();

                // Recalcular KPIs
                BloqueosActivosCount = _todosLosBloqueados.Count(x => x.EstaActivo);
                BloqueosTemporalesCount = _todosLosBloqueados.Count(x => x.EstaActivo && x.TipoBloqueo == "Temporal");
                BloqueosIndefinidosCount = _todosLosBloqueados.Count(x => x.EstaActivo && x.TipoBloqueo == "Indefinido");
                SancionesLevantadasCount = _todosLosBloqueados.Count(x => !x.EstaActivo);

                int latenciaMs = Math.Max(1, (int)(DateTime.UtcNow - inicioMs).TotalMilliseconds);
                EstadoClusterSql = $"Cluster PostgreSQL [Online • Latencia: {latenciaMs}ms]";
                MensajeToastSincronizacion = $"{BloqueosActivosCount} directivas de bloqueo activo aplicadas en torniquetes";
                MostrarToastSincronizacion = true;

                AplicarFiltroYPaginacion();
            }
            catch (Exception ex)
            {
                EstadoClusterSql = "Cluster PostgreSQL [Error de conexión]";
                MessageBox.Show($"Error al cargar lista de bloqueados: {ex.Message}",
                    "Lista Negra / Bloqueados", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusqueda?.Trim() ?? string.Empty;

            var filtrados = _todosLosBloqueados.Where(b =>
            {
                bool coincideTexto =
                    string.IsNullOrEmpty(q) ||
                    b.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    b.Documento.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    b.CodigoRfid.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    b.Motivo.Contains(q, StringComparison.OrdinalIgnoreCase);

                bool coincideTipo =
                    string.IsNullOrEmpty(FiltroTipoBloqueo) ||
                    FiltroTipoBloqueo == "Todos los tipos" ||
                    b.TipoBloqueo.Equals(FiltroTipoBloqueo, StringComparison.OrdinalIgnoreCase);

                bool coincideEstado =
                    string.IsNullOrEmpty(FiltroEstadoBloqueo) ||
                    FiltroEstadoBloqueo == "Todos los estados" ||
                    (FiltroEstadoBloqueo == "Estado: Activo" && b.EstaActivo) ||
                    (FiltroEstadoBloqueo == "Levantado" && !b.EstaActivo);

                return coincideTexto && coincideTipo && coincideEstado;
            }).ToList();

            TotalRegistros = filtrados.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalRegistros / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            var pagina = filtrados
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            ListaBloqueados.Clear();
            foreach (var item in pagina)
                ListaBloqueados.Add(item);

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
        }

        // =========================================================
        // MODAL "+ NUEVO BLOQUEO" Y ACCIONES CRUD
        // =========================================================
        private void FiltrarPersonasModal(string filtro)
        {
            string q = filtro?.Trim() ?? string.Empty;
            var coincidencias = string.IsNullOrEmpty(q)
                ? _todasLasPersonas
                : _todasLasPersonas.Where(p =>
                    p.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    p.Documento.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

            PersonasFiltradas.Clear();
            foreach (var p in coincidencias)
                PersonasFiltradas.Add(p);
        }

        private void AbrirModalNuevoBloqueo()
        {
            FiltrarPersonasModal(string.Empty);
            PersonaModalSeleccionada = PersonasFiltradas.FirstOrDefault();
            TipoModalSeleccionado = "Temporal";
            FechaFinModal = DateTime.Today.AddDays(7);
            MotivoModal = string.Empty;
            MostrarModalNuevoBloqueo = true;
        }

        private async Task GuardarBloqueoAsync()
        {
            if (PersonaModalSeleccionada == null && PersonasFiltradas.Count == 1)
                PersonaModalSeleccionada = PersonasFiltradas[0];

            if (PersonaModalSeleccionada == null)
            {
                MessageBox.Show("Seleccione una persona válida para bloquear.",
                    "Nuevo Bloqueo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(MotivoModal))
            {
                MessageBox.Show("Ingrese el motivo de la sanción.",
                    "Nuevo Bloqueo", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime fechaFin;
            if (EsBloqueoTemporalModal)
            {
                if (!FechaFinModal.HasValue || FechaFinModal.Value.Date < DateTime.Today)
                {
                    MessageBox.Show("Seleccione una fecha de finalización válida.",
                        "Nuevo Bloqueo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                fechaFin = DateTime.SpecifyKind(FechaFinModal.Value.Date.AddHours(23).AddMinutes(59), DateTimeKind.Unspecified);
            }
            else
            {
                fechaFin = DateTime.SpecifyKind(new DateTime(2099, 12, 31, 23, 59, 0), DateTimeKind.Unspecified);
            }

            try
            {
                DateTime inicio = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
                var nuevo = new Bloqueados(
                    0,
                    PersonaModalSeleccionada.PersonaId,
                    inicio,
                    true,
                    MotivoModal.Trim(),
                    fechaFin);

                await _bloqueadosDao.Crear(nuevo);
                MostrarModalNuevoBloqueo = false;
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar bloqueo: {ex.Message}",
                    "Nuevo Bloqueo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MostrarDetalle(BloqueadoGridItem? item)
        {
            if (item == null) return;

            string msg =
                $"ID Sanción: #{item.BloqueadoId}\n" +
                $"Persona: {item.SoloNombre}\n" +
                $"Documento: {item.Documento}\n" +
                $"Tarjeta RFID: {item.CodigoRfid}\n" +
                $"Tipo: {item.TipoBloqueo}\n" +
                $"Vigencia: {item.FechaFinTexto}\n" +
                $"Estado: {item.Estado}\n\n" +
                $"Motivo:\n{item.Motivo}";

            MessageBox.Show(msg, "Detalle de Restricción Perimetral", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task LevantarOReactivarBloqueoAsync(BloqueadoGridItem? item)
        {
            if (item == null) return;

            bool nuevoEstado = !item.EstaActivo;
            string accionTexto = nuevoEstado ? "reactivar el bloqueo" : "levantar la sanción";

            if (MessageBox.Show($"¿Desea {accionTexto} de {item.SoloNombre}?",
                "Confirmar Acción", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
                return;

            try
            {
                DateTime inicio = DateTime.SpecifyKind(item.FechaInicio, DateTimeKind.Unspecified);
                DateTime finBase = item.FechaFin == default ? new DateTime(2099, 12, 31, 23, 59, 0) : item.FechaFin;
                DateTime fin = DateTime.SpecifyKind(finBase, DateTimeKind.Unspecified);

                var actualizado = new Bloqueados(
                    item.BloqueadoId,
                    item.PersonaId,
                    inicio,
                    nuevoEstado,
                    item.Motivo,
                    fin);

                await _bloqueadosDao.Actualizar(actualizado);
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar estado del bloqueo: {ex.Message}",
                    "Lista de Bloqueados", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportarCsv()
        {
            if (_todosLosBloqueados.Count == 0)
            {
                MessageBox.Show("No hay registros en la lista de bloqueados para exportar.",
                    "Exportar Lista", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Title = "Exportar Lista de Bloqueados",
                Filter = "Archivo CSV (Excel)|*.csv",
                FileName = $"Lista_Bloqueados_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("ID;Persona;Documento;RFID;Motivo;Tipo;Vigencia;Estado");

            foreach (var b in _todosLosBloqueados)
            {
                sb.AppendLine($"\"{b.BloqueadoId}\";\"{b.SoloNombre}\";\"{b.Documento}\";\"{b.CodigoRfid}\";\"{b.Motivo.Replace("\"", "'")}\";\"{b.TipoBloqueo}\";\"{b.FechaFinTexto}\";\"{b.Estado}\"");
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Lista de bloqueados exportada correctamente.",
                "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public sealed record PersonaBloqueoOpcion(
        int PersonaId,
        string NombreCompleto,
        string Documento,
        string TextoDisplay)
    {
        public override string ToString() => TextoDisplay;
    }

    public sealed class BloqueadoGridItem
    {
        public int BloqueadoId { get; set; }
        public int PersonaId { get; set; }
        public string NombreCompleto { get; set; } = string.Empty;
        public string SoloNombre { get; set; } = string.Empty;
        public string Documento { get; set; } = string.Empty;
        public string CodigoRfid { get; set; } = string.Empty;
        public string Motivo { get; set; } = string.Empty;
        public string TipoBloqueo { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public string FechaFinTexto { get; set; } = string.Empty;
        public bool EstaActivo { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}