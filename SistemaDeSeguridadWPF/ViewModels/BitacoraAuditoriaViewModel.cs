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
    public class BitacoraAuditoriaViewModel : ViewModelBase
    {
        private readonly ILogsSistemasDao _logsDao;
        private readonly IUsuariosDao _usuariosDao;
        private readonly IPersonasDao _personasDao;
        private readonly IPerfilesDao _perfilesDao;

        private List<EventoAuditoriaItem> _todosLosEventos = new();

        public ObservableCollection<EventoAuditoriaItem> ListaEventosAuditoria { get; } = new();
        public ObservableCollection<string> ListaModulosFiltro { get; } = new() { "Todos los Módulos" };
        public ObservableCollection<string> ListaAccionesFiltro { get; } = new() { "Todas las Acciones" };

        // =========================================================
        // FILTROS DE BÚSQUEDA
        // =========================================================
        private string _textoBusquedaAuditoria = string.Empty;
        public string TextoBusquedaAuditoria
        {
            get => _textoBusquedaAuditoria;
            set
            {
                if (SetProperty(ref _textoBusquedaAuditoria, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private DateTime? _fechaFiltroSeleccionada;
        public DateTime? FechaFiltroSeleccionada
        {
            get => _fechaFiltroSeleccionada;
            set
            {
                if (SetProperty(ref _fechaFiltroSeleccionada, value))
                {
                    OnPropertyChanged(nameof(TieneFechaFiltro));
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        public bool TieneFechaFiltro => FechaFiltroSeleccionada.HasValue;

        private string _moduloFiltroSeleccionado = "Todos los Módulos";
        public string ModuloFiltroSeleccionado
        {
            get => _moduloFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _moduloFiltroSeleccionado, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private string _accionFiltroSeleccionado = "Todas las Acciones";
        public string AccionFiltroSeleccionado
        {
            get => _accionFiltroSeleccionado;
            set
            {
                if (SetProperty(ref _accionFiltroSeleccionado, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        // =========================================================
        // PAGINACIÓN Y CONTADORES
        // =========================================================
        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        public int FilasPorPagina { get; } = 10;

        private string _rangoMostrado = "0-0";
        public string RangoMostrado
        {
            get => _rangoMostrado;
            set => SetProperty(ref _rangoMostrado, value);
        }

        private int _totalEventos;
        public int TotalEventos
        {
            get => _totalEventos;
            set => SetProperty(ref _totalEventos, value);
        }

        public string PaginaActualTexto => $"Pág. {_paginaActual} / {_totalPaginas}";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand LimpiarFechaFiltroCommand { get; }
        public ICommand ExportarAuditoriaCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        public BitacoraAuditoriaViewModel()
            : this(new LogsSistemasApiDao(), new UsuariosApiDao(), new PersonasApiDao(), new PerfilesApiDao())
        {
        }

        public BitacoraAuditoriaViewModel(
            ILogsSistemasDao logsDao,
            IUsuariosDao usuariosDao,
            IPersonasDao personasDao,
            IPerfilesDao perfilesDao)
        {
            _logsDao = logsDao ?? throw new ArgumentNullException(nameof(logsDao));
            _usuariosDao = usuariosDao ?? throw new ArgumentNullException(nameof(usuariosDao));
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _perfilesDao = perfilesDao ?? throw new ArgumentNullException(nameof(perfilesDao));

            LimpiarFechaFiltroCommand = new RelayCommand(_ => FechaFiltroSeleccionada = null);
            ExportarAuditoriaCommand = new RelayCommand(_ => ExportarCsv());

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
        }

        // =========================================================
        // CARGA DE DATOS DESDE API (TblLogsSistema + Usuarios + Personas + Perfiles)
        // =========================================================
        public async Task CargarDatosAsync()
        {
            try
            {
                var logsTask = _logsDao.ObtenerTodos();
                var usuariosTask = _usuariosDao.ObtenerTodos();
                var personasTask = _personasDao.ObtenerTodos();
                var perfilesTask = _perfilesDao.ObtenerTodos();

                await Task.WhenAll(logsTask, usuariosTask, personasTask, perfilesTask);

                var logs = logsTask.Result ?? new List<LogSistemas>();
                var usuarios = usuariosTask.Result ?? new List<Usuarios>();
                var personas = personasTask.Result ?? new List<Persona>();
                var perfiles = perfilesTask.Result ?? new List<Perfil>();

                var mapaUsuarios = usuarios.ToDictionary(u => u.UsuarioId, u => u);
                var mapaPersonas = personas.ToDictionary(p => p.PersonaId, p => p);
                var mapaPerfiles = perfiles.ToDictionary(pf => pf.PerfilId, pf => pf.Nombre);

                _todosLosEventos = logs
                    .OrderByDescending(l => l.FechaOrigen)
                    .ThenByDescending(l => l.LogId)
                    .Select(log =>
                    {
                        string nombreUsuario = $"Usuario #{log.UsuarioId}";
                        string emailUsuario = "sistema@ueb.edu.bo";
                        string rolUsuario = "Admin. Sistema";

                        if (mapaUsuarios.TryGetValue(log.UsuarioId, out var usr))
                        {
                            emailUsuario = string.IsNullOrWhiteSpace(usr.Correo) ? emailUsuario : usr.Correo;

                            if (mapaPerfiles.TryGetValue(usr.PerfilId, out var nombrePerfil) &&
                                !string.IsNullOrWhiteSpace(nombrePerfil))
                            {
                                rolUsuario = nombrePerfil;
                            }

                            if (mapaPersonas.TryGetValue(usr.PersonaId, out var per))
                            {
                                string full = $"{per.Nombre} {per.Apellidos}".Trim();
                                if (!string.IsNullOrWhiteSpace(full))
                                    nombreUsuario = full;
                            }
                            else if (!string.IsNullOrWhiteSpace(usr.Correo))
                            {
                                nombreUsuario = usr.Correo.Split('@')[0];
                            }
                        }

                        string accionNormalizada = NormalizarAccion(log.Accion);
                        string modulo = string.IsNullOrWhiteSpace(log.Modulo) ? "Sistema" : log.Modulo.Trim();

                        return new EventoAuditoriaItem
                        {
                            LogId = log.LogId,
                            FechaOrigen = log.FechaOrigen,
                            FechaHoraTexto = log.FechaOrigen == default
                                ? "-"
                                : log.FechaOrigen.ToString("dd/MM/yyyy HH:mm:ss"),
                            NombreUsuario = nombreUsuario,
                            RolUsuario = rolUsuario,
                            EmailUsuario = emailUsuario,
                            TipoAccion = accionNormalizada,
                            ModuloAfectado = modulo,
                            DetalleCambio = string.IsNullOrWhiteSpace(log.Detalle) ? "-" : log.Detalle,
                            IpDispositivo = string.IsNullOrWhiteSpace(log.Origen) ? "127.0.0.1 • Local" : log.Origen
                        };
                    })
                    .ToList();

                // Poblar ComboBoxes de Módulos y Acciones dinámicamente
                string modPrevio = ModuloFiltroSeleccionado;
                ListaModulosFiltro.Clear();
                ListaModulosFiltro.Add("Todos los Módulos");
                foreach (var mod in _todosLosEventos
                    .Select(e => e.ModuloAfectado)
                    .Where(m => !string.IsNullOrWhiteSpace(m))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(m => m))
                {
                    ListaModulosFiltro.Add(mod);
                }
                ModuloFiltroSeleccionado = ListaModulosFiltro.Contains(modPrevio) ? modPrevio : "Todos los Módulos";

                string accPrevia = AccionFiltroSeleccionado;
                ListaAccionesFiltro.Clear();
                ListaAccionesFiltro.Add("Todas las Acciones");
                foreach (var acc in _todosLosEventos
                    .Select(e => e.TipoAccion)
                    .Where(a => !string.IsNullOrWhiteSpace(a))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(a => a))
                {
                    ListaAccionesFiltro.Add(acc);
                }
                AccionFiltroSeleccionado = ListaAccionesFiltro.Contains(accPrevia) ? accPrevia : "Todas las Acciones";

                AplicarFiltroYPaginacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la bitácora de auditoría: {ex.Message}",
                    "Bitácora de Auditoría", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private static string NormalizarAccion(string? accionRaw)
        {
            if (string.IsNullOrWhiteSpace(accionRaw)) return "CREACIÓN";
            string upper = accionRaw.Trim().ToUpperInvariant();

            if (upper.Contains("EDIT") || upper.Contains("ACTUALIZ") || upper.Contains("MODIFIC") || upper.Contains("UPDATE"))
                return "EDICIÓN";
            if (upper.Contains("ELIMIN") || upper.Contains("BORR") || upper.Contains("DELETE"))
                return "ELIMINACIÓN";
            if (upper.Contains("LOGIN") || upper.Contains("SESI") || upper.Contains("ACCESO"))
                return "LOGIN";
            if (upper.Contains("CREA") || upper.Contains("INSERT") || upper.Contains("REGISTR"))
                return "CREACIÓN";

            return upper;
        }

        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusquedaAuditoria?.Trim() ?? string.Empty;

            var filtrados = _todosLosEventos.Where(e =>
            {
                bool coincideTexto =
                    string.IsNullOrEmpty(q) ||
                    e.NombreUsuario.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    e.EmailUsuario.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    e.DetalleCambio.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    e.ModuloAfectado.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    e.TipoAccion.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    e.IpDispositivo.Contains(q, StringComparison.OrdinalIgnoreCase);

                bool coincideFecha =
                    !FechaFiltroSeleccionada.HasValue ||
                    e.FechaOrigen.Date == FechaFiltroSeleccionada.Value.Date;

                bool coincideModulo =
                    string.IsNullOrEmpty(ModuloFiltroSeleccionado) ||
                    ModuloFiltroSeleccionado == "Todos los Módulos" ||
                    e.ModuloAfectado.Equals(ModuloFiltroSeleccionado, StringComparison.OrdinalIgnoreCase);

                bool coincideAccion =
                    string.IsNullOrEmpty(AccionFiltroSeleccionado) ||
                    AccionFiltroSeleccionado == "Todas las Acciones" ||
                    e.TipoAccion.Equals(AccionFiltroSeleccionado, StringComparison.OrdinalIgnoreCase);

                return coincideTexto && coincideFecha && coincideModulo && coincideAccion;
            }).ToList();

            TotalEventos = filtrados.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalEventos / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            var pagina = filtrados
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            ListaEventosAuditoria.Clear();
            foreach (var item in pagina)
                ListaEventosAuditoria.Add(item);

            if (TotalEventos == 0)
            {
                RangoMostrado = "0-0";
            }
            else
            {
                int inicio = ((_paginaActual - 1) * FilasPorPagina) + 1;
                int fin = Math.Min(_paginaActual * FilasPorPagina, TotalEventos);
                RangoMostrado = $"{inicio}-{fin}";
            }

            OnPropertyChanged(nameof(PaginaActualTexto));
        }

        private void ExportarCsv()
        {
            if (_todosLosEventos.Count == 0)
            {
                MessageBox.Show("No hay eventos de auditoría para exportar.",
                    "Exportar Bitácora", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dlg = new SaveFileDialog
            {
                Title = "Exportar Bitácora de Auditoría",
                Filter = "Archivo CSV (Excel)|*.csv",
                FileName = $"Bitacora_Auditoria_{DateTime.Now:yyyyMMdd_HHmm}.csv"
            };

            if (dlg.ShowDialog() != true) return;

            var sb = new StringBuilder();
            sb.AppendLine("ID;Fecha y Hora;Usuario;Rol;Correo;Accion;Modulo;Detalle;IP / Dispositivo");

            foreach (var e in _todosLosEventos)
            {
                sb.AppendLine($"\"{e.LogId}\";\"{e.FechaHoraTexto}\";\"{e.NombreUsuario}\";\"{e.RolUsuario}\";\"{e.EmailUsuario}\";\"{e.TipoAccion}\";\"{e.ModuloAfectado}\";\"{e.DetalleCambio.Replace("\"", "'")}\";\"{e.IpDispositivo}\"");
            }

            File.WriteAllText(dlg.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Bitácora exportada correctamente.",
                "Exportación Exitosa", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    public sealed class EventoAuditoriaItem
    {
        public int LogId { get; set; }
        public DateTime FechaOrigen { get; set; }
        public string FechaHoraTexto { get; set; } = string.Empty;
        public string NombreUsuario { get; set; } = string.Empty;
        public string RolUsuario { get; set; } = string.Empty;
        public string EmailUsuario { get; set; } = string.Empty;
        public string TipoAccion { get; set; } = string.Empty;
        public string ModuloAfectado { get; set; } = string.Empty;
        public string DetalleCambio { get; set; } = string.Empty;
        public string IpDispositivo { get; set; } = string.Empty;
    }
}