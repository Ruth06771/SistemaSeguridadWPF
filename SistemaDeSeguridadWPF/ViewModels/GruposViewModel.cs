using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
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

        private List<Grupo> _gruposCache = new();
        private List<GrupoDetalle> _detallesCache = new();
        private List<Academico> _academicosCache = new();
        private List<Externo> _externosCache = new();
        private List<Materia> _materiasCache = new();
        private List<Persona> _personasCache = new();

        private List<GrupoRowItem> _gruposFiltradosAll = new();
        private List<GrupoDetalleRowItem> _detalleFiltradosAll = new();
        private List<AcademicoRowItem> _academicoFiltradosAll = new();
        private List<ExternoRowItem> _externoFiltradosAll = new();

        private int _grupoIdEdicion = 0;
        private int _grupoDetalleIdEdicion = 0;
        private bool _esEdicionAcademico = false;
        private bool _esEdicionExterno = false;

        private bool _syncDetGrupo;
        private bool _syncDetPersona;
        private bool _syncAcaGrupo;
        private bool _syncAcaMateria;
        private bool _syncExtGrupo;

        private const int PageSize = 6;

        // =========================================================
        // NAVEGACIÓN DE SECCIÓN ACTIVA (1=Grupos, 2=Detalle, 3=Académico, 4=Externo)
        // =========================================================
        private int _seccionActiva = 1;
        public int SeccionActiva
        {
            get => _seccionActiva;
            set
            {
                if (SetProperty(ref _seccionActiva, value))
                {
                    OnPropertyChanged(nameof(EsSeccionGrupos));
                    OnPropertyChanged(nameof(EsSeccionDetalle));
                    OnPropertyChanged(nameof(EsSeccionAcademico));
                    OnPropertyChanged(nameof(EsSeccionExterno));
                    OnPropertyChanged(nameof(TituloSeccionDerecha));
                    OnPropertyChanged(nameof(SubtituloConteoDerecha));
                    OnPropertyChanged(nameof(PlaceholderBuscadorActual));
                    OnPropertyChanged(nameof(TextoBusquedaActual));
                    OnPropertyChanged(nameof(TextoPaginacionActual));
                    OnPropertyChanged(nameof(PuedeRetrocederPagina));
                    OnPropertyChanged(nameof(PuedeAvanzarPagina));
                }
            }
        }

        public bool EsSeccionGrupos => SeccionActiva == 1;
        public bool EsSeccionDetalle => SeccionActiva == 2;
        public bool EsSeccionAcademico => SeccionActiva == 3;
        public bool EsSeccionExterno => SeccionActiva == 4;

        public string TituloSeccionDerecha => SeccionActiva switch
        {
            1 => "1. Grupos Registrados",
            2 => "2. Grupo Detalle (Integrantes)",
            3 => "3. Asignaciones Académicas",
            4 => "4. Grupos Externos",
            _ => "Grupos"
        };

        public string SubtituloConteoDerecha => SeccionActiva switch
        {
            1 => $"{_gruposFiltradosAll.Count} registros",
            2 => $"{_detalleFiltradosAll.Count} registros",
            3 => $"{_academicoFiltradosAll.Count} registros",
            4 => $"{_externoFiltradosAll.Count} registros",
            _ => "0 registros"
        };

        public string PlaceholderBuscadorActual => SeccionActiva switch
        {
            1 => "Buscar grupo por ID, descripción o tipo...",
            2 => "Buscar integrante por persona, CI, rol o grupo...",
            3 => "Buscar asignación por nombre de grupo, materia o ID...",
            4 => "Buscar externo por nombre de actividad o ID de grupo...",
            _ => "Buscar..."
        };

        // =========================================================
        // COLECCIONES PAGINADAS DE LAS 4 TABLAS Y COMBOS
        // =========================================================
        public ObservableCollection<GrupoRowItem> Grupos { get; } = new();
        public ObservableCollection<GrupoDetalleRowItem> GruposDetalle { get; } = new();
        public ObservableCollection<AcademicoRowItem> Academicos { get; } = new();
        public ObservableCollection<ExternoRowItem> Externos { get; } = new();

        public ObservableCollection<GrupoComboItem> GruposCombo { get; } = new();
        public ObservableCollection<PersonaComboItem> PersonasCombo { get; } = new();
        public ObservableCollection<MateriaComboItem> MateriasCombo { get; } = new();

        public ICollectionView DetalleGruposView { get; }
        public ICollectionView DetallePersonasView { get; }
        public ICollectionView AcademicoGruposView { get; }
        public ICollectionView AcademicoMateriasView { get; }
        public ICollectionView ExternoGruposView { get; }

        public ObservableCollection<string> TiposGrupoOpciones { get; } =
            new() { "Académico", "Externo" };

        public ObservableCollection<string> EstadosActivosOpciones { get; } =
            new() { "Activo", "Inactivo" };

        public ObservableCollection<string> EstadosDetalleOpciones { get; } =
            new() { "Habilitado", "Suspendido" };

        public ObservableCollection<string> RolesDetalleOpciones { get; } =
            new() { "Estudiante", "Docente", "Auxiliar", "Invitado", "Coordinador" };

        // =========================================================
        // BUSCADOR INDEPENDIENTE Y PAGINACIÓN POR CADA TABLA
        // =========================================================
        private string _searchGrupos = string.Empty;
        private string _searchDetalle = string.Empty;
        private string _searchAcademico = string.Empty;
        private string _searchExterno = string.Empty;

        private int _paginaGrupos = 1;
        private int _paginaDetalle = 1;
        private int _paginaAcademico = 1;
        private int _paginaExterno = 1;

        public string TextoBusquedaActual
        {
            get => SeccionActiva switch
            {
                1 => _searchGrupos,
                2 => _searchDetalle,
                3 => _searchAcademico,
                4 => _searchExterno,
                _ => string.Empty
            };
            set
            {
                switch (SeccionActiva)
                {
                    case 1:
                        if (_searchGrupos != value) { _searchGrupos = value; _paginaGrupos = 1; AplicarFiltroYPaginacionGrupos(); }
                        break;
                    case 2:
                        if (_searchDetalle != value) { _searchDetalle = value; _paginaDetalle = 1; AplicarFiltroYPaginacionDetalle(); }
                        break;
                    case 3:
                        if (_searchAcademico != value) { _searchAcademico = value; _paginaAcademico = 1; AplicarFiltroYPaginacionAcademico(); }
                        break;
                    case 4:
                        if (_searchExterno != value) { _searchExterno = value; _paginaExterno = 1; AplicarFiltroYPaginacionExterno(); }
                        break;
                }
                OnPropertyChanged();
                ActualizarEstadoPieDerecho();
            }
        }

        private int TotalPaginasActual => SeccionActiva switch
        {
            1 => Math.Max(1, (int)Math.Ceiling(_gruposFiltradosAll.Count / (double)PageSize)),
            2 => Math.Max(1, (int)Math.Ceiling(_detalleFiltradosAll.Count / (double)PageSize)),
            3 => Math.Max(1, (int)Math.Ceiling(_academicoFiltradosAll.Count / (double)PageSize)),
            4 => Math.Max(1, (int)Math.Ceiling(_externoFiltradosAll.Count / (double)PageSize)),
            _ => 1
        };

        private int PaginaActual => SeccionActiva switch
        {
            1 => _paginaGrupos,
            2 => _paginaDetalle,
            3 => _paginaAcademico,
            4 => _paginaExterno,
            _ => 1
        };

        public bool PuedeRetrocederPagina => PaginaActual > 1;
        public bool PuedeAvanzarPagina => PaginaActual < TotalPaginasActual;

        public string TextoPaginacionActual => $"Página {PaginaActual} de {TotalPaginasActual}";

        private GrupoRowItem? _selectedGrupo;
        public GrupoRowItem? SelectedGrupo
        {
            get => _selectedGrupo;
            set
            {
                if (SetProperty(ref _selectedGrupo, value) && value != null)
                {
                    DetalleGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                    AcademicoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                    ExternoGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == value.GrupoId);
                }
            }
        }

        private string _statusMessage = "Listo.";
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }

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

        public string BotonGrupoTexto => _grupoIdEdicion == 0 ? "+ Crear Grupo" : "✓ Actualizar Grupo";

        // =========================================================
        // FORMULARIO 2: dbo.TblGruposDetalle (CON SELECCIÓN MÚLTIPLE)
        // =========================================================
        private string _textoBusquedaDetGrupo = string.Empty;
        public string TextoBusquedaDetGrupo
        {
            get => _textoBusquedaDetGrupo;
            set
            {
                if (SetProperty(ref _textoBusquedaDetGrupo, value) && !_syncDetGrupo)
                {
                    DetalleGruposView.Refresh();
                    if (!IsDropDownDetGrupoOpen) IsDropDownDetGrupoOpen = true;
                }
            }
        }

        private bool _isDropDownDetGrupoOpen;
        public bool IsDropDownDetGrupoOpen
        {
            get => _isDropDownDetGrupoOpen;
            set
            {
                if (SetProperty(ref _isDropDownDetGrupoOpen, value) && value &&
                    DetalleGrupoSeleccionado != null && TextoBusquedaDetGrupo == DetalleGrupoSeleccionado.DisplayText)
                {
                    _syncDetGrupo = true;
                    TextoBusquedaDetGrupo = string.Empty;
                    _syncDetGrupo = false;
                    DetalleGruposView.Refresh();
                }
            }
        }

        private GrupoComboItem? _detalleGrupoSeleccionado;
        public GrupoComboItem? DetalleGrupoSeleccionado
        {
            get => _detalleGrupoSeleccionado;
            set
            {
                if (SetProperty(ref _detalleGrupoSeleccionado, value) && value != null)
                {
                    _syncDetGrupo = true;
                    TextoBusquedaDetGrupo = value.DisplayText;
                    _syncDetGrupo = false;
                    IsDropDownDetGrupoOpen = false;
                }
            }
        }

        private string _textoBusquedaDetPersona = string.Empty;
        public string TextoBusquedaDetPersona
        {
            get => _textoBusquedaDetPersona;
            set
            {
                if (SetProperty(ref _textoBusquedaDetPersona, value) && !_syncDetPersona)
                {
                    DetallePersonasView.Refresh();
                }
            }
        }

        private bool _isDropDownDetPersonaOpen;
        public bool IsDropDownDetPersonaOpen
        {
            get => _isDropDownDetPersonaOpen;
            set => SetProperty(ref _isDropDownDetPersonaOpen, value);
        }

        private PersonaComboItem? _detallePersonaSeleccionada;
        public PersonaComboItem? DetallePersonaSeleccionada
        {
            get => _detallePersonaSeleccionada;
            set
            {
                if (SetProperty(ref _detallePersonaSeleccionada, value) && value != null)
                {
                    _syncDetPersona = true;
                    TextoBusquedaDetPersona = value.DisplayText;
                    _syncDetPersona = false;
                    IsDropDownDetPersonaOpen = false;
                }
            }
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

        public bool EsCreacionDetalle => _grupoDetalleIdEdicion == 0;

        public string CantidadPersonasSeleccionadasTexto
        {
            get
            {
                int count = PersonasCombo.Count(p => p.IsSelected);
                return count == 0 ? "0 seleccionadas" : $"{count} seleccionada(s)";
            }
        }

        public string BotonDetalleTexto
        {
            get
            {
                if (_grupoDetalleIdEdicion != 0) return "✓ Actualizar Integrante";
                int count = PersonasCombo.Count(p => p.IsSelected);
                return count > 1 ? $"+ Agregar ({count})" : "+ Agregar Integrante";
            }
        }

        // =========================================================
        // FORMULARIO 3: dbo.TblAcademico
        // =========================================================
        private string _textoBusquedaAcaGrupo = string.Empty;
        public string TextoBusquedaAcaGrupo
        {
            get => _textoBusquedaAcaGrupo;
            set
            {
                if (SetProperty(ref _textoBusquedaAcaGrupo, value) && !_syncAcaGrupo)
                {
                    AcademicoGruposView.Refresh();
                    if (!IsDropDownAcaGrupoOpen) IsDropDownAcaGrupoOpen = true;
                }
            }
        }

        private bool _isDropDownAcaGrupoOpen;
        public bool IsDropDownAcaGrupoOpen
        {
            get => _isDropDownAcaGrupoOpen;
            set
            {
                if (SetProperty(ref _isDropDownAcaGrupoOpen, value) && value &&
                    AcademicoGrupoSeleccionado != null && TextoBusquedaAcaGrupo == AcademicoGrupoSeleccionado.DisplayText)
                {
                    _syncAcaGrupo = true;
                    TextoBusquedaAcaGrupo = string.Empty;
                    _syncAcaGrupo = false;
                    AcademicoGruposView.Refresh();
                }
            }
        }

        private GrupoComboItem? _academicoGrupoSeleccionado;
        public GrupoComboItem? AcademicoGrupoSeleccionado
        {
            get => _academicoGrupoSeleccionado;
            set
            {
                if (SetProperty(ref _academicoGrupoSeleccionado, value) && value != null)
                {
                    _syncAcaGrupo = true;
                    TextoBusquedaAcaGrupo = value.DisplayText;
                    _syncAcaGrupo = false;
                    IsDropDownAcaGrupoOpen = false;
                }
            }
        }

        private string _textoBusquedaAcaMateria = string.Empty;
        public string TextoBusquedaAcaMateria
        {
            get => _textoBusquedaAcaMateria;
            set
            {
                if (SetProperty(ref _textoBusquedaAcaMateria, value) && !_syncAcaMateria)
                {
                    AcademicoMateriasView.Refresh();
                    if (!IsDropDownAcaMateriaOpen) IsDropDownAcaMateriaOpen = true;
                }
            }
        }

        private bool _isDropDownAcaMateriaOpen;
        public bool IsDropDownAcaMateriaOpen
        {
            get => _isDropDownAcaMateriaOpen;
            set
            {
                if (SetProperty(ref _isDropDownAcaMateriaOpen, value) && value &&
                    AcademicoMateriaSeleccionada != null && TextoBusquedaAcaMateria == AcademicoMateriaSeleccionada.DisplayText)
                {
                    _syncAcaMateria = true;
                    TextoBusquedaAcaMateria = string.Empty;
                    _syncAcaMateria = false;
                    AcademicoMateriasView.Refresh();
                }
            }
        }

        private MateriaComboItem? _academicoMateriaSeleccionada;
        public MateriaComboItem? AcademicoMateriaSeleccionada
        {
            get => _academicoMateriaSeleccionada;
            set
            {
                if (SetProperty(ref _academicoMateriaSeleccionada, value) && value != null)
                {
                    _syncAcaMateria = true;
                    TextoBusquedaAcaMateria = value.DisplayText;
                    _syncAcaMateria = false;
                    IsDropDownAcaMateriaOpen = false;
                }
            }
        }

        private string _academicoNombreGrupo = string.Empty;
        public string AcademicoNombreGrupo
        {
            get => _academicoNombreGrupo;
            set => SetProperty(ref _academicoNombreGrupo, value);
        }

        public string BotonAcademicoTexto => !_esEdicionAcademico ? "+ Vincular Académico" : "✓ Actualizar Académico";

        // =========================================================
        // FORMULARIO 4: dbo.TblExterno
        // =========================================================
        private string _textoBusquedaExtGrupo = string.Empty;
        public string TextoBusquedaExtGrupo
        {
            get => _textoBusquedaExtGrupo;
            set
            {
                if (SetProperty(ref _textoBusquedaExtGrupo, value) && !_syncExtGrupo)
                {
                    ExternoGruposView.Refresh();
                    if (!IsDropDownExtGrupoOpen) IsDropDownExtGrupoOpen = true;
                }
            }
        }

        private bool _isDropDownExtGrupoOpen;
        public bool IsDropDownExtGrupoOpen
        {
            get => _isDropDownExtGrupoOpen;
            set
            {
                if (SetProperty(ref _isDropDownExtGrupoOpen, value) && value &&
                    ExternoGrupoSeleccionado != null && TextoBusquedaExtGrupo == ExternoGrupoSeleccionado.DisplayText)
                {
                    _syncExtGrupo = true;
                    TextoBusquedaExtGrupo = string.Empty;
                    _syncExtGrupo = false;
                    ExternoGruposView.Refresh();
                }
            }
        }

        private GrupoComboItem? _externoGrupoSeleccionado;
        public GrupoComboItem? ExternoGrupoSeleccionado
        {
            get => _externoGrupoSeleccionado;
            set
            {
                if (SetProperty(ref _externoGrupoSeleccionado, value) && value != null)
                {
                    _syncExtGrupo = true;
                    TextoBusquedaExtGrupo = value.DisplayText;
                    _syncExtGrupo = false;
                    IsDropDownExtGrupoOpen = false;
                }
            }
        }

        private string _externoNombre = string.Empty;
        public string ExternoNombre
        {
            get => _externoNombre;
            set => SetProperty(ref _externoNombre, value);
        }

        public string BotonExternoTexto => !_esEdicionExterno ? "+ Vincular Externo" : "✓ Actualizar Externo";

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand CambiarSeccionCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }

        public ICommand GuardarGrupoCommand { get; }
        public ICommand LimpiarGrupoCommand { get; }
        public ICommand EditarGrupoCommand { get; }
        public ICommand ToggleEstadoGrupoCommand { get; }
        public ICommand EliminarGrupoCommand { get; }

        public ICommand GuardarDetalleCommand { get; }
        public ICommand LimpiarDetalleCommand { get; }
        public ICommand EditarDetalleCommand { get; }
        public ICommand ToggleEstadoDetalleCommand { get; }
        public ICommand EliminarDetalleCommand { get; }
        public ICommand SeleccionarTodasPersonasDetalleCommand { get; }
        public ICommand DeseleccionarTodasPersonasDetalleCommand { get; }

        public ICommand GuardarAcademicoCommand { get; }
        public ICommand LimpiarAcademicoCommand { get; }
        public ICommand EditarAcademicoCommand { get; }
        public ICommand EliminarAcademicoCommand { get; }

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

            DetalleGruposView = new ListCollectionView(GruposCombo)
            {
                Filter = obj => FiltrarGrupoItem(obj, TextoBusquedaDetGrupo, DetalleGrupoSeleccionado)
            };
            DetallePersonasView = new ListCollectionView(PersonasCombo)
            {
                Filter = obj => FiltrarPersonaItem(obj, TextoBusquedaDetPersona, DetallePersonaSeleccionada)
            };
            AcademicoGruposView = new ListCollectionView(GruposCombo)
            {
                Filter = obj => FiltrarGrupoItem(obj, TextoBusquedaAcaGrupo, AcademicoGrupoSeleccionado)
            };
            AcademicoMateriasView = new ListCollectionView(MateriasCombo)
            {
                Filter = obj => FiltrarMateriaItem(obj, TextoBusquedaAcaMateria, AcademicoMateriaSeleccionada)
            };
            ExternoGruposView = new ListCollectionView(GruposCombo)
            {
                Filter = obj => FiltrarGrupoItem(obj, TextoBusquedaExtGrupo, ExternoGrupoSeleccionado)
            };

            CambiarSeccionCommand = new RelayCommand(p =>
            {
                if (p is string s && int.TryParse(s, out int sec))
                    SeccionActiva = sec;
            });

            PaginaAnteriorCommand = new RelayCommand(_ => CambiarPagina(-1));
            PaginaSiguienteCommand = new RelayCommand(_ => CambiarPagina(1));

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
            SeleccionarTodasPersonasDetalleCommand = new RelayCommand(_ =>
            {
                foreach (PersonaComboItem item in DetallePersonasView)
                    item.IsSelected = true;
            });
            DeseleccionarTodasPersonasDetalleCommand = new RelayCommand(_ =>
            {
                foreach (var item in PersonasCombo)
                    item.IsSelected = false;
            });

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

        private void CambiarPagina(int delta)
        {
            switch (SeccionActiva)
            {
                case 1:
                    _paginaGrupos = Math.Clamp(_paginaGrupos + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionGrupos();
                    break;
                case 2:
                    _paginaDetalle = Math.Clamp(_paginaDetalle + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionDetalle();
                    break;
                case 3:
                    _paginaAcademico = Math.Clamp(_paginaAcademico + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionAcademico();
                    break;
                case 4:
                    _paginaExterno = Math.Clamp(_paginaExterno + delta, 1, TotalPaginasActual);
                    AplicarFiltroYPaginacionExterno();
                    break;
            }
            ActualizarEstadoPieDerecho();
        }

        private void ActualizarEstadoPieDerecho()
        {
            OnPropertyChanged(nameof(SubtituloConteoDerecha));
            OnPropertyChanged(nameof(TextoPaginacionActual));
            OnPropertyChanged(nameof(PuedeRetrocederPagina));
            OnPropertyChanged(nameof(PuedeAvanzarPagina));
        }

        private static bool FiltrarGrupoItem(object obj, string filtro, GrupoComboItem? seleccionado)
        {
            if (obj is not GrupoComboItem item) return false;
            string q = filtro?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(q)) return true;
            if (seleccionado != null && q.Equals(seleccionado.DisplayText, StringComparison.OrdinalIgnoreCase)) return true;

            return item.GrupoId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                   item.DisplayText.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        private static bool FiltrarPersonaItem(object obj, string filtro, PersonaComboItem? seleccionado)
        {
            if (obj is not PersonaComboItem item) return false;
            string q = filtro?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(q)) return true;

            return item.PersonaId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                   item.DisplayText.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        private static bool FiltrarMateriaItem(object obj, string filtro, MateriaComboItem? seleccionado)
        {
            if (obj is not MateriaComboItem item) return false;
            string q = filtro?.Trim() ?? string.Empty;
            if (string.IsNullOrEmpty(q)) return true;
            if (seleccionado != null && q.Equals(seleccionado.DisplayText, StringComparison.OrdinalIgnoreCase)) return true;

            return item.MateriaId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                   item.DisplayText.Contains(q, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // CARGA GENERAL (SIN AUTO-SELECCIÓN EN FORMULARIOS)
        // =========================================================
        public async Task CargarTodoAsync()
        {
            try
            {
                StatusMessage = "Sincronizando datos con PostgreSQL...";

                _gruposCache = await SafeLoadAsync(() => _grupoDao.ObtenerTodos());
                _detallesCache = await SafeLoadAsync(() => _grupoDetalleDao.ObtenerTodos());
                _academicosCache = await SafeLoadAsync(() => _academicoDao.ObtenerTodos());
                _externosCache = await SafeLoadAsync(() => _externoDao.ObtenerTodos());
                _materiasCache = await SafeLoadAsync(() => _materiaDao.ObtenerTodos());
                _personasCache = await SafeLoadAsync(() => _personasDao.ObtenerTodos());

                GruposCombo.Clear();
                foreach (var g in _gruposCache)
                    GruposCombo.Add(new GrupoComboItem(g.GrupoId, $"#{g.GrupoId} - {g.Descripcion}"));

                PersonasCombo.Clear();
                foreach (var p in _personasCache)
                {
                    var item = new PersonaComboItem(p.PersonaId, $"{p.NombreCompleto()} ({p.NumeroCarnet})");
                    item.PropertyChanged += (_, e) =>
                    {
                        if (e.PropertyName == nameof(PersonaComboItem.IsSelected))
                        {
                            OnPropertyChanged(nameof(CantidadPersonasSeleccionadasTexto));
                            OnPropertyChanged(nameof(BotonDetalleTexto));
                        }
                    };
                    PersonasCombo.Add(item);
                }
                OnPropertyChanged(nameof(CantidadPersonasSeleccionadasTexto));
                OnPropertyChanged(nameof(BotonDetalleTexto));

                MateriasCombo.Clear();
                foreach (var m in _materiasCache)
                    MateriasCombo.Add(new MateriaComboItem(m.MateriaId, $"{m.Codigo} - {m.Nombre}"));

                AplicarFiltroYPaginacionGrupos();
                AplicarFiltroYPaginacionDetalle();
                AplicarFiltroYPaginacionAcademico();
                AplicarFiltroYPaginacionExterno();

                ActualizarEstadoPieDerecho();
                StatusMessage = "Datos sincronizados correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error al cargar datos: {ex.Message}";
            }
        }

        private void AplicarFiltroYPaginacionGrupos()
        {
            string q = _searchGrupos?.Trim() ?? string.Empty;
            _gruposFiltradosAll = _gruposCache
                .Where(g => string.IsNullOrEmpty(q) ||
                            g.GrupoId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            g.Descripcion.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            g.TipoGrupo.Contains(q, StringComparison.OrdinalIgnoreCase))
                .Select(g => new GrupoRowItem(g.GrupoId, g.Descripcion, g.TipoGrupo, g.Estado))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_gruposFiltradosAll.Count / (double)PageSize));
            if (_paginaGrupos > totalPags) _paginaGrupos = totalPags;

            Grupos.Clear();
            foreach (var item in _gruposFiltradosAll.Skip((_paginaGrupos - 1) * PageSize).Take(PageSize))
                Grupos.Add(item);
        }

        private void AplicarFiltroYPaginacionDetalle()
        {
            string q = _searchDetalle?.Trim() ?? string.Empty;
            _detalleFiltradosAll = _detallesCache
                .Select(d =>
                {
                    var persona = _personasCache.FirstOrDefault(p => p.PersonaId == d.PersonaId);
                    string nombrePersona = persona != null ? persona.NombreCompleto() : $"Persona #{d.PersonaId}";
                    string ciPersona = persona?.NumeroCarnet ?? "---";
                    return new GrupoDetalleRowItem(d.GrupoDetalleId, d.GrupoId, d.PersonaId, nombrePersona, ciPersona, d.Fecha, d.Tipo, d.Estado);
                })
                .Where(d => string.IsNullOrEmpty(q) ||
                            d.GrupoDetalleId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            d.GrupoId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            d.NombrePersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            d.CiPersona.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            d.Tipo.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_detalleFiltradosAll.Count / (double)PageSize));
            if (_paginaDetalle > totalPags) _paginaDetalle = totalPags;

            GruposDetalle.Clear();
            foreach (var item in _detalleFiltradosAll.Skip((_paginaDetalle - 1) * PageSize).Take(PageSize))
                GruposDetalle.Add(item);
        }

        private void AplicarFiltroYPaginacionAcademico()
        {
            string q = _searchAcademico?.Trim() ?? string.Empty;
            _academicoFiltradosAll = _academicosCache
                .Select(a =>
                {
                    var mat = _materiasCache.FirstOrDefault(m => m.MateriaId == a.MateriaId);
                    string nombreMat = mat != null ? $"{mat.Codigo} - {mat.Nombre}" : $"Materia #{a.MateriaId}";
                    return new AcademicoRowItem(a.GrupoId, a.MateriaId, nombreMat, a.NombreGrupo);
                })
                .Where(a => string.IsNullOrEmpty(q) ||
                            a.GrupoId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            a.NombreGrupo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            a.MateriaDescripcion.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_academicoFiltradosAll.Count / (double)PageSize));
            if (_paginaAcademico > totalPags) _paginaAcademico = totalPags;

            Academicos.Clear();
            foreach (var item in _academicoFiltradosAll.Skip((_paginaAcademico - 1) * PageSize).Take(PageSize))
                Academicos.Add(item);
        }

        private void AplicarFiltroYPaginacionExterno()
        {
            string q = _searchExterno?.Trim() ?? string.Empty;
            _externoFiltradosAll = _externosCache
                .Select(e => new ExternoRowItem(e.GrupoId, e.Nombre))
                .Where(e => string.IsNullOrEmpty(q) ||
                            e.GrupoId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase) ||
                            e.NombreExterno.Contains(q, StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPags = Math.Max(1, (int)Math.Ceiling(_externoFiltradosAll.Count / (double)PageSize));
            if (_paginaExterno > totalPags) _paginaExterno = totalPags;

            Externos.Clear();
            foreach (var item in _externoFiltradosAll.Skip((_paginaExterno - 1) * PageSize).Take(PageSize))
                Externos.Add(item);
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
            SeccionActiva = 1;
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
        // CRUD 2: dbo.TblGruposDetalle (CREACIÓN MASIVA Y EDICIÓN)
        // =========================================================
        private async Task GuardarDetalleAsync()
        {
            try
            {
                if (DetalleGrupoSeleccionado == null)
                {
                    StatusMessage = "Seleccione primero el Grupo.";
                    return;
                }

                DateTime fecha = DateTime.SpecifyKind((DetalleFecha ?? DateTime.Now).Date, DateTimeKind.Unspecified);
                string estadoValor = DetalleEstado.Equals("Habilitado", StringComparison.OrdinalIgnoreCase)
                    ? "Habilitado"
                    : "Suspendido";

                // MODO EDICIÓN (1 fila desde el lápiz de la tabla)
                if (_grupoDetalleIdEdicion != 0)
                {
                    if (DetallePersonaSeleccionada == null)
                    {
                        StatusMessage = "Seleccione la persona a actualizar.";
                        return;
                    }

                    var entidadEdit = new GrupoDetalle(
                        _grupoDetalleIdEdicion,
                        DetallePersonaSeleccionada.PersonaId,
                        DetalleGrupoSeleccionado.GrupoId,
                        fecha,
                        DetalleTipo,
                        estadoValor);

                    await _grupoDetalleDao.Actualizar(entidadEdit);
                    LimpiarDetalle();
                    await CargarTodoAsync();
                    StatusMessage = "Integrante actualizado en dbo.TblGruposDetalle.";
                    return;
                }

                // MODO CREACIÓN MASIVA (varias personas marcadas con CheckBox)
                var seleccionadas = PersonasCombo.Where(p => p.IsSelected).ToList();
                if (seleccionadas.Count == 0)
                {
                    StatusMessage = "Marque al menos una persona de la lista.";
                    return;
                }

                int agregados = 0;
                int duplicados = 0;

                foreach (var per in seleccionadas)
                {
                    bool yaExiste = _detallesCache.Any(d =>
                        d.GrupoId == DetalleGrupoSeleccionado.GrupoId &&
                        d.PersonaId == per.PersonaId);

                    if (yaExiste)
                    {
                        duplicados++;
                        continue;
                    }

                    var nuevo = new GrupoDetalle(
                        0,
                        per.PersonaId,
                        DetalleGrupoSeleccionado.GrupoId,
                        fecha,
                        DetalleTipo,
                        estadoValor);

                    await _grupoDetalleDao.Crear(nuevo);
                    agregados++;
                }

                LimpiarDetalle();
                await CargarTodoAsync();

                StatusMessage = duplicados > 0
                    ? $"Se agregaron {agregados} integrante(s) ({duplicados} ya pertenecían al grupo)."
                    : $"Se agregaron {agregados} integrante(s) al grupo.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error en Detalle de Grupo: {ex.Message}";
            }
        }

        private void CargarDetalleParaEdicion(GrupoDetalleRowItem? item)
        {
            if (item == null) return;
            SeccionActiva = 2;
            _grupoDetalleIdEdicion = item.GrupoDetalleId;
            DetalleGrupoSeleccionado = GruposCombo.FirstOrDefault(g => g.GrupoId == item.GrupoId);
            DetallePersonaSeleccionada = PersonasCombo.FirstOrDefault(p => p.PersonaId == item.PersonaId);
            DetalleTipo = item.Tipo;
            DetalleEstado = item.EsHabilitado ? "Habilitado" : "Suspendido";
            DetalleFecha = item.Fecha;
            OnPropertyChanged(nameof(EsCreacionDetalle));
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
                    DateTime.SpecifyKind(item.Fecha.Date, DateTimeKind.Unspecified), item.Tipo, nuevoEstado);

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

            _syncDetGrupo = true;
            DetalleGrupoSeleccionado = null;
            TextoBusquedaDetGrupo = string.Empty;
            _syncDetGrupo = false;
            DetalleGruposView.Refresh();

            _syncDetPersona = true;
            DetallePersonaSeleccionada = null;
            TextoBusquedaDetPersona = string.Empty;
            _syncDetPersona = false;

            foreach (var p in PersonasCombo)
                p.IsSelected = false;

            DetallePersonasView.Refresh();

            DetalleTipo = "Estudiante";
            DetalleEstado = "Habilitado";
            DetalleFecha = DateTime.Today;
            OnPropertyChanged(nameof(EsCreacionDetalle));
            OnPropertyChanged(nameof(CantidadPersonasSeleccionadasTexto));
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
            SeccionActiva = 3;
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

            _syncAcaGrupo = true;
            AcademicoGrupoSeleccionado = null;
            TextoBusquedaAcaGrupo = string.Empty;
            _syncAcaGrupo = false;
            AcademicoGruposView.Refresh();

            _syncAcaMateria = true;
            AcademicoMateriaSeleccionada = null;
            TextoBusquedaAcaMateria = string.Empty;
            _syncAcaMateria = false;
            AcademicoMateriasView.Refresh();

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
            SeccionActiva = 4;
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

            _syncExtGrupo = true;
            ExternoGrupoSeleccionado = null;
            TextoBusquedaExtGrupo = string.Empty;
            _syncExtGrupo = false;
            ExternoGruposView.Refresh();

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
    // MODELOS VISUALES PARA FILAS Y BUSCADORES
    // =========================================================
    public sealed record GrupoComboItem(int GrupoId, string DisplayText)
    {
        public override string ToString() => DisplayText;
    }

    public sealed class PersonaComboItem : ViewModelBase
    {
        public int PersonaId { get; }
        public string DisplayText { get; }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public PersonaComboItem(int personaId, string displayText)
        {
            PersonaId = personaId;
            DisplayText = displayText;
        }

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