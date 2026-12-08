// Importa las clases que se conectan a la API/Base de datos (DAOs)
using CD.Repositories;
// Importa las entidades del negocio (Area, Persona, Lector, etc.)
using CN.Entidades;
// Importa las interfaces (contratos) de acceso a datos
using CN.Interfaces;
// Importa tus clases base de MVVM (ViewModelBase, RelayCommand, AsyncRelayCommand)
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
// Permite usar ObservableCollection (una lista que avisa a la pantalla cuando cambia)
using System.Collections.ObjectModel;
// Permite filtrar, ordenar y transformar listas con .Where(), .Select(), .ToDictionary()
using System.Linq;
// Permite usar async, await y Task para no congelar la ventana
using System.Threading.Tasks;
// Permite usar MessageBox para mostrar ventanas emergentes
using System.Windows;
// Permite usar ICommand para conectar botones del XAML con métodos de C#
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    // Hereda de ViewModelBase para que la pantalla se entere cuando cambian los valores
    public class AlertasMonitoreoViewModel : ViewModelBase
    {
        // Variables privadas que guardan los objetos encargados de pedir datos a la API
        private readonly ICentroAlertasDao _centroAlertasDao;
        private readonly IRegistroAccesoDao _registroAccesoDao;
        private readonly IAreaDao _areaDao;
        private readonly IPersonasDao _personasDao;
        private readonly ILectoresDao _lectoresDao;

        // Lista interna en memoria con TODAS las alertas (sin filtrar ni paginar)
        private List<AlertaMonitoreoGridItem> _todasLasAlertas = new();

        // Lista pública conectada a la tabla (DataGrid) en pantalla; solo tiene las 8 filas de la página actual
        public ObservableCollection<AlertaMonitoreoGridItem> ListaAlertas { get; } = new();

        // Lista de opciones para el ComboBox (desplegable) de filtros
        public ObservableCollection<string> OpcionesFiltroAlerta { get; } =
            new() { "Solo Activas", "Todas las Alertas", "Resueltas" };

        // =========================================================
        // 3 TARJETAS KPI SUPERIORES (Números grandes de arriba)
        // =========================================================
        private int _alertasActivasCount;
        public int AlertasActivasCount
        {
            get => _alertasActivasCount;
            // SetProperty cambia el valor y avisa a la pantalla para que actualice el número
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
                // Cada vez que escribes una letra en el buscador:
                if (SetProperty(ref _textoBusquedaAlerta, value))
                {
                    _paginaActual = 1; // Vuelve a la página 1
                    AplicarFiltroYPaginacion(); // Filtra la tabla al instante
                }
            }
        }

        private string _filtroEstadoAlerta = "Solo Activas";
        public string FiltroEstadoAlerta
        {
            get => _filtroEstadoAlerta;
            set
            {
                // Cada vez que cambias el desplegable de estado:
                if (SetProperty(ref _filtroEstadoAlerta, value))
                {
                    _paginaActual = 1; // Vuelve a la página 1
                    AplicarFiltroYPaginacion(); // Refresca la tabla
                }
            }
        }

        // Texto de la etiqueta (chip) que muestra qué filtro está activo
        private string _chipFiltroTexto = "▼ Filtro Activo: Solo Activas (0)  ✕";
        public string ChipFiltroTexto
        {
            get => _chipFiltroTexto;
            set => SetProperty(ref _chipFiltroTexto, value);
        }

        // Controla si la etiqueta (chip) del filtro es visible o se oculta
        private bool _mostrarChipFiltro = true;
        public bool MostrarChipFiltro
        {
            get => _mostrarChipFiltro;
            set => SetProperty(ref _mostrarChipFiltro, value);
        }

        // =========================================================
        // PAGINACIÓN Y TOAST (Notificación flotante)
        // =========================================================
        private int _paginaActual = 1; // Página que estás viendo ahora
        private int _totalPaginas = 1; // Total de páginas calculadas
        public int FilasPorPagina { get; } = 8; // Máximo 8 filas por página

        private string _rangoMostrado = "0-0"; // Ej: "1-8"
        public string RangoMostrado
        {
            get => _rangoMostrado;
            set => SetProperty(ref _rangoMostrado, value);
        }

        private int _totalAlertas; // Cantidad total de alertas tras filtrar
        public int TotalAlertas
        {
            get => _totalAlertas;
            set => SetProperty(ref _totalAlertas, value);
        }

        private bool _mostrarToastBitacora = true; // Muestra u oculta el aviso inferior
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
        // COMANDOS (Acciones de los botones de la pantalla)
        // =========================================================
        public ICommand VerDetalleAlertaCommand { get; } // Botón para inspeccionar/archivar una alerta
        public ICommand LimpiarFiltroChipCommand { get; } // Botón "X" del chip de filtro
        public ICommand PaginaAnteriorCommand { get; } // Botón "<" de paginación
        public ICommand PaginaSiguienteCommand { get; } // Botón ">" de paginación

        // Constructor vacío: crea los DAOs reales y se los pasa al constructor principal
        public AlertasMonitoreoViewModel()
            : this(
                new CentroAlertasApiDao(),
                new RegistroAccesosApiDao(),
                new AreaApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao())
        {
        }

        // Constructor principal: recibe los DAOs y configura qué hace cada botón
        public AlertasMonitoreoViewModel(
            ICentroAlertasDao centroAlertasDao,
            IRegistroAccesoDao registroAccesoDao,
            IAreaDao areaDao,
            IPersonasDao personasDao,
            ILectoresDao lectoresDao)
        {
            // Guarda los DAOs; si alguno viene nulo, lanza error inmediatamente
            _centroAlertasDao = centroAlertasDao ?? throw new ArgumentNullException(nameof(centroAlertasDao));
            _registroAccesoDao = registroAccesoDao ?? throw new ArgumentNullException(nameof(registroAccesoDao));
            _areaDao = areaDao ?? throw new ArgumentNullException(nameof(areaDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _lectoresDao = lectoresDao ?? throw new ArgumentNullException(nameof(lectoresDao));

            // Al hacer clic en ver detalle, ejecuta InspeccionarAlertaAsync pasándole la fila elegida
            VerDetalleAlertaCommand = new AsyncRelayCommand(p => InspeccionarAlertaAsync(p as AlertaMonitoreoGridItem));
            // Al cerrar el chip de filtro, cambia el filtro a "Todas las Alertas"
            LimpiarFiltroChipCommand = new RelayCommand(_ => FiltroEstadoAlerta = "Todas las Alertas");

            // Botón página anterior: si no estás en la página 1, resta 1 y recarga la tabla
            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaActual > 1)
                {
                    _paginaActual--;
                    AplicarFiltroYPaginacion();
                }
            });

            // Botón página siguiente: si no estás en la última página, suma 1 y recarga la tabla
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
                // Prepara las 5 consultas a la API al mismo tiempo (sin esperar una por una)
                var alertasTask = _centroAlertasDao.ObtenerTodos();
                var registrosTask = _registroAccesoDao.ObtenerTodos();
                var areasTask = _areaDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var lectoresTask = _lectoresDao.ObtenerTodos();

                // Espera a que las 5 consultas terminen en paralelo
                await Task.WhenAll(alertasTask, registrosTask, areasTask, personasTask, lectoresTask);

                // Extrae los resultados; si alguno vino nulo, crea una lista vacía para evitar errores
                var alertas = alertasTask.Result ?? new List<CentroAlertas>();
                var registros = registrosTask.Result ?? new List<RegistroAcceso>();
                var areas = areasTask.Result ?? new List<Area>();
                var personas = personasTask.Result ?? new List<Persona>();
                var lectores = lectoresTask.Result ?? new List<Lector>();

                // Convierte las listas en diccionarios (Clave = ID, Valor = Objeto) para buscar súper rápido
                var mapaRegistros = registros.ToDictionary(r => r.RegistroAccesoId, r => r);
                var mapaAreas = areas.ToDictionary(a => a.AreaId, a => a);
                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);

                // 1. Calcula el KPI de Lectores en Línea
                int totalLectores = lectores.Count; // Total de lectores registrados
                int lectoresActivos = lectores.Count(l => l.Estado); // Cuántos tienen Estado == true
                int porcentaje = totalLectores > 0
                    ? (int)Math.Round((double)lectoresActivos * 100 / totalLectores) // Saca el porcentaje
                    : 0;

                // Actualiza los textos de la tarjeta KPI en pantalla
                LectoresEnLineaTexto = $"{lectoresActivos} / {totalLectores}";
                LectoresOperatividadTexto = $"{porcentaje}% operatividad (dbo.TblLectores: sLector_estado = 1)";

                // 2. Calcula el KPI de Intentos Denegados de HOY
                DateTime hoy = DateTime.Today;
                // Cuenta los registros donde Autorizado es falso Y la fecha es igual a hoy
                IntentosDenegadosHoyCount = registros.Count(r =>
                    !r.Autorizado && r.FechaHora.Date == hoy);

                // 3. Une los datos de las distintas tablas para armar cada fila de la tabla visual
                _todasLasAlertas = alertas
                    .OrderByDescending(a => a.FechaHora) // Ordena de la más reciente a la más antigua
                    .Select(a =>
                    {
                        // Busca el nombre del área usando el AreaId de la alerta
                        string nombreArea = $"Área #{a.AreaId}";
                        if (mapaAreas.TryGetValue(a.AreaId, out var area))
                        {
                            // Si tiene código de aula lo muestra entre paréntesis; si no, solo el nombre
                            nombreArea = string.IsNullOrWhiteSpace(area.CodigoAula)
                                ? area.Nombre
                                : $"{area.Nombre} ({area.CodigoAula})";
                        }

                        // Valores por defecto por si no se encuentra el registro o la persona
                        string nombrePersona = "Desconocido";
                        string documento = "Sin documento";
                        string motivo = "Acceso Denegado";
                        int lectorId = 0;

                        // Busca el registro de acceso asociado a esta alerta
                        if (mapaRegistros.TryGetValue(a.RegistroAccesoId, out var reg))
                        {
                            lectorId = reg.LectorId;
                            if (!string.IsNullOrWhiteSpace(reg.MotivoDenegacion))
                                motivo = reg.MotivoDenegacion;

                            // Con el PersonaId del registro, busca los datos de la persona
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

                        // Clasifica la alerta según palabras clave del motivo
                        string tipoAlerta = ClasificarTipoAlerta(motivo);
                        // Si ocurrió en las últimas 24 horas, se considera "Activa"
                        bool esRecienteActiva = a.FechaHora >= DateTime.Now.AddHours(-24);

                        // Crea el objeto listo para mostrarse como fila en la tabla
                        return new AlertaMonitoreoGridItem
                        {
                            CentroAlertaId = a.CentroAlertaId,
                            AreaId = a.AreaId,
                            RegistroAccesoId = a.RegistroAccesoId,
                            LectorId = lectorId,
                            IdAlertaFormateado = $"ALT-{a.CentroAlertaId:D4}", // Ej: ALT-0015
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

                // Actualiza el KPI de alertas activas y el mensaje flotante inferior
                AlertasActivasCount = _todasLasAlertas.Count(x => x.EsActiva);
                MensajeToastBitacora = $"Mostrando {IntentosDenegadosHoyCount} accesos denegados de hoy";
                MostrarToastBitacora = true;

                // Aplica el filtro actual y llena la tabla con las primeras 8 filas
                AplicarFiltroYPaginacion();
            }
            catch (Exception ex)
            {
                // Si falla la conexión con la API, muestra una ventana de error
                MessageBox.Show($"Error al sincronizar Alertas y Monitoreo: {ex.Message}",
                    "Alertas y Monitoreo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Método auxiliar: lee el texto del motivo y devuelve una categoría corta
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

        // Filtra la lista completa en memoria y recorta solo los 8 elementos de la página actual
        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusquedaAlerta?.Trim() ?? string.Empty;

            var filtradas = _todasLasAlertas.Where(a =>
            {
                // 1. Verifica si el texto escrito coincide con alguna columna de la fila
                bool coincideTexto =
                    string.IsNullOrEmpty(q) ||
                    a.IdAlertaFormateado.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.NombreArea.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.TipoAlerta.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.NombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.DocumentoTexto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    a.MotivoDenegacion.Contains(q, StringComparison.OrdinalIgnoreCase);

                // 2. Verifica si cumple con el filtro del desplegable (Activas, Resueltas o Todas)
                bool coincideEstado =
                    string.IsNullOrEmpty(FiltroEstadoAlerta) ||
                    FiltroEstadoAlerta == "Todas las Alertas" ||
                    (FiltroEstadoAlerta == "Solo Activas" && a.EsActiva) ||
                    (FiltroEstadoAlerta == "Resueltas" && !a.EsActiva);

                return coincideTexto && coincideEstado;
            }).ToList();

            // Calcula cuántas páginas existen en total según los resultados filtrados
            TotalAlertas = filtradas.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalAlertas / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            // Actualiza la visibilidad y el texto del chip de filtro
            if (FiltroEstadoAlerta == "Todas las Alertas")
            {
                MostrarChipFiltro = false;
            }
            else
            {
                MostrarChipFiltro = true;
                ChipFiltroTexto = $"▼ Filtro Activo: {FiltroEstadoAlerta} ({TotalAlertas})  ✕";
            }

            // Salta las páginas anteriores (.Skip) y toma solo 8 filas (.Take)
            var pagina = filtradas
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            // Limpia la tabla visual y mete las 8 filas nuevas
            ListaAlertas.Clear();
            foreach (var item in pagina)
                ListaAlertas.Add(item);

            // Actualiza el texto del rango mostrado (ej: "1-8" o "9-14")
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

        // Muestra los detalles de una alerta y permite eliminarla/archivarla si el usuario confirma
        private async Task InspeccionarAlertaAsync(AlertaMonitoreoGridItem? item)
        {
            if (item == null) return;

            // Arma el mensaje completo con todos los datos de la incidencia
            string detalle =
                $"ID Alerta: {item.IdAlertaFormateado}\n" +
                $"Nombre de Área: {item.NombreArea}\n" +
                $"Tipo de Alerta: {item.TipoAlerta}\n" +
                $"Fecha y Hora: {item.FechaHoraTexto}\n" +
                $"Nombre Persona: {item.NombrePersona} ({item.DocumentoTexto})\n" +
                $"Motivo Detallado: {item.MotivoDenegacion}\n" +
                $"Registro Acceso ID: #{item.RegistroAccesoId}\n\n" +
                $"¿Desea marcar esta alerta como atendida/archivada (eliminarla de alertas activas)?";

            // Muestra un cuadro de diálogo con botones Sí / No
            var resp = MessageBox.Show(detalle, "Inspección de Incidencia Perimetral",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);

            // Si el usuario hace clic en "Sí":
            if (resp == MessageBoxResult.Yes)
            {
                try
                {
                    await _centroAlertasDao.Eliminar(item.CentroAlertaId); // La borra en la API
                    await CargarDatosAsync(); // Vuelve a descargar todo para refrescar la pantalla
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"No se pudo archivar la alerta: {ex.Message}",
                        "Alertas y Monitoreo", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }

    // Clase auxiliar (DTO de vista) que representa una sola fila lista para dibujarse en el DataGrid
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