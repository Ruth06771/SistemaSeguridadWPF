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
    public class PersonasViewModel : ViewModelBase
    {
        private readonly IPersonasDao _personasDao;
        private readonly IContactoEmergenciaDao _contactoDao;
        private readonly ITiposAccesoDao _tiposAccesoDao;
        private readonly IAccesoPersonaDao _accesoPersonaDao;

        private List<AccesoPersona> _accesosPersonaCache = new();
        private List<TiposAcceso> _tiposAccesoCache = new();

        private int _personaIdEdicion = 0;
        private DateTime _fechaRegistroEdicion = DateTime.Now;
        private bool _estadoEdicion = true;
        private string _tarjetaUidEdicion = string.Empty;
        private string _tarjetaPinEdicion = string.Empty;
        private bool _tarjetaEstadoEdicion = false;

        // =========================================================
        // CONTROL DE PESTAÑAS
        // =========================================================
        private bool _isRegisterTab = true;
        public bool IsRegisterTab
        {
            get => _isRegisterTab;
            set
            {
                if (SetProperty(ref _isRegisterTab, value))
                {
                    OnPropertyChanged(nameof(IsCardTab));
                }
            }
        }

        public bool IsCardTab => !IsRegisterTab;

        // =========================================================
        // PESTAÑA 1: DATOS PERSONALES
        // =========================================================
        private string _nombre = string.Empty;
        public string Nombre
        {
            get => _nombre;
            set => SetProperty(ref _nombre, value);
        }

        private string _apellidos = string.Empty;
        public string Apellidos
        {
            get => _apellidos;
            set => SetProperty(ref _apellidos, value);
        }

        private string _ci = string.Empty;
        public string Ci
        {
            get => _ci;
            set => SetProperty(ref _ci, value);
        }

        private string _correo = string.Empty;
        public string Correo
        {
            get => _correo;
            set => SetProperty(ref _correo, value);
        }

        private string _telefono = string.Empty;
        public string Telefono
        {
            get => _telefono;
            set => SetProperty(ref _telefono, value);
        }

        private string _direccion = string.Empty;
        public string Direccion
        {
            get => _direccion;
            set => SetProperty(ref _direccion, value);
        }

        private string _sexo = "Femenino";
        public string Sexo
        {
            get => _sexo;
            set => SetProperty(ref _sexo, value);
        }

        private string _tipoSangre = "O+";
        public string TipoSangre
        {
            get => _tipoSangre;
            set => SetProperty(ref _tipoSangre, value);
        }

        private string _tipoPersona = "Estudiante";
        public string TipoPersona
        {
            get => _tipoPersona;
            set => SetProperty(ref _tipoPersona, value);
        }

        private DateTime? _fechaNacimiento;
        public DateTime? FechaNacimiento
        {
            get => _fechaNacimiento;
            set => SetProperty(ref _fechaNacimiento, value);
        }

        // LISTAS DE OPCIONES
        public ObservableCollection<string> Sexos { get; } =
            new ObservableCollection<string> { "Femenino", "Masculino", "Otro" };

        public ObservableCollection<string> TiposSangre { get; } =
            new ObservableCollection<string>
            {
                "O+", "O-", "A+", "A-",
                "B+", "B-", "AB+", "AB-"
            };

        public ObservableCollection<string> TiposPersona { get; } =
            new ObservableCollection<string>
            {
                "Estudiante",
                "Docente",
                "Administrativo",
                "Visita",
                "Becario",
                "Pasante",
                "Auxiliar"
            };

        // LISTA PARA EL FILTRO DE LA TABLA
        public ObservableCollection<string> FiltrosTipoPersona { get; } =
            new ObservableCollection<string>
            {
                "Todos",
                "Estudiante",
                "Docente",
                "Administrativo",
                "Visita",
                "Becario",
                "Pasante",
                "Auxiliar"
            };

        private string _selectedTipoFiltro = "Todos";
        public string SelectedTipoFiltro
        {
            get => _selectedTipoFiltro;
            set
            {
                if (SetProperty(ref _selectedTipoFiltro, value))
                {
                    PersonasView.Refresh();
                    OnPropertyChanged(nameof(TableMessage));
                }
            }
        }

        // CONTACTOS DE EMERGENCIA
        public ObservableCollection<ContactoEmergenciaInput> Contactos { get; } =
            new ObservableCollection<ContactoEmergenciaInput>();

        // PERSONAS REGISTRADAS (CONECTADAS A LA API REAL)
        public ObservableCollection<PersonaVisualItem> Personas { get; } =
            new ObservableCollection<PersonaVisualItem>();

        public ICollectionView PersonasView { get; }

        // BUSCADOR DE TABLA
        private string _searchText = string.Empty;
        public string SearchText
        {
            get => _searchText;
            set
            {
                if (SetProperty(ref _searchText, value))
                {
                    PersonasView.Refresh();
                    OnPropertyChanged(nameof(TableMessage));
                }
            }
        }

        // MENSAJES DE FORMULARIO Y TABLA
        private string _formMessage = "Conectado al servidor.";
        public string FormMessage
        {
            get => _formMessage;
            set => SetProperty(ref _formMessage, value);
        }

        public string TotalPersonasLabel => $"{Personas.Count} personas registradas";

        public string TableMessage =>
            $"Mostrando {PersonasView.Cast<object>().Count()} de {Personas.Count} registros";

        // =========================================================
        // PESTAÑA 2: VINCULAR / REGISTRAR TARJETA (CONECTADO A BACKEND)
        // =========================================================
        public ObservableCollection<TipoAccesoOpcionItem> MetodosCredencial { get; } =
            new ObservableCollection<TipoAccesoOpcionItem>();

        public ObservableCollection<AccesoPersonaVisualItem> AccesosPersonaActual { get; } =
            new ObservableCollection<AccesoPersonaVisualItem>();

        // TABLA CONSOLIDADA DE REGISTROS (TblAccesoPersona + Persona + TblTiposAcceso)
        public ObservableCollection<RegistroAccesoConsolidadoItem> TodosLosRegistrosAcceso { get; } =
            new ObservableCollection<RegistroAccesoConsolidadoItem>();

        private string _filtroTablaAccesos = string.Empty;
        public string FiltroTablaAccesos
        {
            get => _filtroTablaAccesos;
            set
            {
                if (SetProperty(ref _filtroTablaAccesos, value))
                {
                    ActualizarTablaRegistrosAcceso();
                }
            }
        }

        public string ContadorRegistrosTablaLabel => $"{TodosLosRegistrosAcceso.Count} vínculo(s) registrado(s)";

        public bool TieneAccesosVinculados => AccesosPersonaActual.Count > 0;
        public bool NoTieneAccesosVinculados => AccesosPersonaActual.Count == 0;
        public string ContadorAccesosPersonaLabel => $"{AccesosPersonaActual.Count} activo(s)";

        private bool _mostrarFormNuevoTipo = false;
        public bool MostrarFormNuevoTipo
        {
            get => _mostrarFormNuevoTipo;
            set => SetProperty(ref _mostrarFormNuevoTipo, value);
        }

        private string _nuevoTipoAccesoNombre = string.Empty;
        public string NuevoTipoAccesoNombre
        {
            get => _nuevoTipoAccesoNombre;
            set => SetProperty(ref _nuevoTipoAccesoNombre, value);
        }

        private PersonaVisualItem? _selectedCardPerson;
        public PersonaVisualItem? SelectedCardPerson
        {
            get => _selectedCardPerson;
            set
            {
                if (SetProperty(ref _selectedCardPerson, value))
                {
                    OnPropertyChanged(nameof(CardPersonIdLabel));
                    OnPropertyChanged(nameof(CardPersonName));
                    OnPropertyChanged(nameof(CardPersonCiLabel));
                    OnPropertyChanged(nameof(CardPersonRol));
                    OnPropertyChanged(nameof(CardPersonStatusText));
                    OnPropertyChanged(nameof(CardCurrentUid));
                    OnPropertyChanged(nameof(CardCredentialStatus));
                    OnPropertyChanged(nameof(CardResumenInferior));

                    if (value != null)
                    {
                        UidTarjetaInput = value.Entidad.TarjetaUid ?? string.Empty;
                        PinInput = value.Entidad.TarjetaPin ?? string.Empty;
                        CardEstadoSeleccionado = value.Entidad.TarjetaEstado ? "Activo" : "Inactivo";
                        SincronizarMetodosPersonaSeleccionada(value.PersonaId);
                    }
                    else
                    {
                        AccesosPersonaActual.Clear();
                        OnPropertyChanged(nameof(TieneAccesosVinculados));
                        OnPropertyChanged(nameof(NoTieneAccesosVinculados));
                        OnPropertyChanged(nameof(ContadorAccesosPersonaLabel));
                    }
                }
            }
        }

        public string CardPersonIdLabel => SelectedCardPerson != null
            ? $"IPERSONAS_ID: {SelectedCardPerson.PersonaId}"
            : "SIN SELECCIÓN";

        public string CardPersonName => SelectedCardPerson?.NombreCompleto ?? "Seleccione un usuario";
        public string CardPersonCiLabel => SelectedCardPerson != null ? $"CI: {SelectedCardPerson.Ci}" : "CI: ---";
        public string CardPersonRol => SelectedCardPerson?.TipoPersona ?? "---";
        public string CardPersonStatusText => SelectedCardPerson?.EstadoTexto ?? "Inactivo";
        public string CardCurrentUid => SelectedCardPerson?.UidTarjeta ?? "Sin Asignar";
        public string CardCredentialStatus => (SelectedCardPerson?.TieneTarjeta == true)
            ? "Tarjeta Vinculada"
            : "Pendiente de Enrolar";

        // Lista dinámica filtrada al escribir en el buscador
        public ObservableCollection<PersonaVisualItem> PersonasPendientesTarjeta { get; } =
            new ObservableCollection<PersonaVisualItem>();

        public string TituloListaTarjeta => string.IsNullOrWhiteSpace(CardPersonSearch)
            ? "OTRAS PERSONAS PENDIENTES:"
            : "RESULTADOS DE BÚSQUEDA:";

        public ObservableCollection<string> EstadosCredencial { get; } =
            new ObservableCollection<string>
            {
                "Activo",
                "Inactivo"
            };

        private string _cardEstadoSeleccionado = "Activo";
        public string CardEstadoSeleccionado
        {
            get => _cardEstadoSeleccionado;
            set => SetProperty(ref _cardEstadoSeleccionado, value);
        }

        // Fecha y hora limpia sin texto extra
        public string FechaOperacionActual => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        public string CardResumenInferior
        {
            get
            {
                if (SelectedCardPerson == null)
                    return "Seleccione una persona de la lista o búsquela por CI / Nombre.";

                var metodosActivos = MetodosCredencial
                    .Where(m => m.IsSelected)
                    .Select(m => m.Nombre)
                    .ToList();

                string metodosTexto = metodosActivos.Count > 0
                    ? string.Join(" + ", metodosActivos)
                    : "Ningún método seleccionado";

                string uidTexto = string.IsNullOrWhiteSpace(UidTarjetaInput)
                    ? "---"
                    : UidTarjetaInput.Trim().ToUpper();

                return $"Se asociará [{metodosTexto}] (UID: {uidTexto}) a {SelectedCardPerson.NombreCompleto} (CI: {SelectedCardPerson.Ci})";
            }
        }

        private string _cardPersonSearch = string.Empty;
        public string CardPersonSearch
        {
            get => _cardPersonSearch;
            set
            {
                if (SetProperty(ref _cardPersonSearch, value))
                {
                    ActualizarListaBusquedaTarjeta();
                    OnPropertyChanged(nameof(TituloListaTarjeta));
                }
            }
        }

        private string _uidTarjetaInput = string.Empty;
        public string UidTarjetaInput
        {
            get => _uidTarjetaInput;
            set
            {
                if (SetProperty(ref _uidTarjetaInput, value))
                {
                    OnPropertyChanged(nameof(CardResumenInferior));
                }
            }
        }

        private string _pinInput = string.Empty;
        public string PinInput
        {
            get => _pinInput;
            set => SetProperty(ref _pinInput, value);
        }

        private string _cardMessage = "Busque y seleccione una persona para comenzar.";
        public string CardMessage
        {
            get => _cardMessage;
            set => SetProperty(ref _cardMessage, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand ShowRegisterTabCommand { get; }
        public ICommand ShowCardTabCommand { get; }

        public ICommand AddContactCommand { get; }
        public ICommand RemoveContactCommand { get; }

        public ICommand ClearFormCommand { get; }
        public ICommand SavePersonCommand { get; }
        public ICommand RefreshCommand { get; }

        public ICommand EditPersonCommand { get; }
        public ICommand SuspendPersonCommand { get; }
        public ICommand DeactivatePersonCommand { get; }

        public ICommand ToggleFiltersCommand { get; }
        public ICommand ExportCommand { get; }

        public ICommand EnrollCardCommand { get; }
        public ICommand SearchCardPersonCommand { get; }
        public ICommand SelectCardPersonCommand { get; }
        public ICommand CancelCardCommand { get; }
        public ICommand ToggleMetodoCredencialCommand { get; }
        public ICommand ToggleFormNuevoTipoCommand { get; }
        public ICommand CrearTipoAccesoCommand { get; }
        public ICommand EliminarAccesoPersonaCommand { get; }

        // =========================================================
        // CONSTRUCTOR CON INYECCIÓN DE DEPENDENCIAS
        // =========================================================
        public PersonasViewModel(
            IPersonasDao personasDao,
            IContactoEmergenciaDao contactoDao,
            ITiposAccesoDao tiposAccesoDao,
            IAccesoPersonaDao accesoPersonaDao)
        {
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _contactoDao = contactoDao ?? throw new ArgumentNullException(nameof(contactoDao));
            _tiposAccesoDao = tiposAccesoDao ?? throw new ArgumentNullException(nameof(tiposAccesoDao));
            _accesoPersonaDao = accesoPersonaDao ?? throw new ArgumentNullException(nameof(accesoPersonaDao));

            Contactos.Add(new ContactoEmergenciaInput());

            PersonasView = CollectionViewSource.GetDefaultView(Personas);
            PersonasView.Filter = FiltrarPersonas;

            ShowRegisterTabCommand = new RelayCommand(_ => IsRegisterTab = true);
            ShowCardTabCommand = new RelayCommand(_ => IsRegisterTab = false);

            AddContactCommand = new RelayCommand(_ => Contactos.Add(new ContactoEmergenciaInput()));
            RemoveContactCommand = new RelayCommand(p =>
            {
                if (p is ContactoEmergenciaInput contacto && Contactos.Count > 1)
                {
                    Contactos.Remove(contacto);
                }
            });

            ClearFormCommand = new RelayCommand(_ => LimpiarFormulario());
            SavePersonCommand = new AsyncRelayCommand(_ => GuardarPersonaAsync());
            RefreshCommand = new AsyncRelayCommand(_ => CargarPersonasAsync());

            // Acciones de la tabla
            EditPersonCommand = new RelayCommand(p => CargarParaEdicion(p as PersonaVisualItem));
            SuspendPersonCommand = new AsyncRelayCommand(p => AlternarEstadoPersonaAsync(p as PersonaVisualItem));
            DeactivatePersonCommand = new AsyncRelayCommand(p => EliminarPersonaAsync(p as PersonaVisualItem));

            ToggleFiltersCommand = new RelayCommand(_ => SelectedTipoFiltro = "Todos");

            ExportCommand = new RelayCommand(_ =>
                MessageBox.Show("La exportación CSV/Excel se implementará posteriormente.", "Exportación"));

            // Acciones de la pestaña de tarjeta
            EnrollCardCommand = new AsyncRelayCommand(_ => AsignarTarjetaAsync());
            SearchCardPersonCommand = new RelayCommand(_ => BuscarPersonaParaTarjeta());
            SelectCardPersonCommand = new RelayCommand(p =>
            {
                if (p is PersonaVisualItem item)
                {
                    SelectedCardPerson = item;
                    CardMessage = $"Usuario {item.NombreCompleto} cargado para enrolamiento.";
                }
            });
            CancelCardCommand = new RelayCommand(_ => LimpiarTarjeta());

            ToggleMetodoCredencialCommand = new RelayCommand(p =>
            {
                if (p is TipoAccesoOpcionItem metodo)
                {
                    metodo.IsSelected = !metodo.IsSelected;
                    OnPropertyChanged(nameof(CardResumenInferior));
                }
            });

            ToggleFormNuevoTipoCommand = new RelayCommand(_ =>
            {
                MostrarFormNuevoTipo = !MostrarFormNuevoTipo;
                NuevoTipoAccesoNombre = string.Empty;
            });

            CrearTipoAccesoCommand = new AsyncRelayCommand(_ => CrearNuevoTipoAccesoAsync());
            EliminarAccesoPersonaCommand = new AsyncRelayCommand(p => EliminarAccesoIndividualAsync(p));

            // Carga inicial desde la Web API
            _ = CargarPersonasAsync();
        }

        // =========================================================
        // CARGAR DATOS DESDE LA API
        // =========================================================
        public async Task CargarPersonasAsync()
        {
            try
            {
                FormMessage = "Cargando registros desde el servidor...";
                var lista = await _personasDao.ObtenerTodos();
                _tiposAccesoCache = await _tiposAccesoDao.ObtenerTodos() ?? new List<TiposAcceso>();
                _accesosPersonaCache = await _accesoPersonaDao.ObtenerTodos() ?? new List<AccesoPersona>();

                MetodosCredencial.Clear();
                if (_tiposAccesoCache.Count > 0)
                {
                    foreach (var tipo in _tiposAccesoCache)
                    {
                        bool defaultSelected = tipo.Estado &&
                            (tipo.Nombre.Contains("RFID", StringComparison.OrdinalIgnoreCase) ||
                             tipo.Nombre.Contains("PIN", StringComparison.OrdinalIgnoreCase));

                        MetodosCredencial.Add(new TipoAccesoOpcionItem(
                            tipo.TipoRegistroId,
                            tipo.Nombre,
                            tipo.Estado,
                            defaultSelected));
                    }
                }
                else
                {
                    MetodosCredencial.Add(new TipoAccesoOpcionItem(1, "Tarjeta RFID", true, true));
                    MetodosCredencial.Add(new TipoAccesoOpcionItem(2, "PIN Seguridad", true, true));
                    MetodosCredencial.Add(new TipoAccesoOpcionItem(3, "Biométrico", false, false));
                }

                Personas.Clear();
                foreach (var entidad in lista)
                {
                    Personas.Add(new PersonaVisualItem(entidad));
                }

                PersonasView.Refresh();
                ActualizarListaBusquedaTarjeta();
                ActualizarTablaRegistrosAcceso();

                // Solo refresca si el usuario ya había buscado/seleccionado a alguien;
                // al entrar por primera vez permanece vacío hasta que busque o seleccione.
                if (SelectedCardPerson != null)
                {
                    SelectedCardPerson = Personas.FirstOrDefault(x => x.PersonaId == SelectedCardPerson.PersonaId);
                }

                OnPropertyChanged(nameof(TotalPersonasLabel));
                OnPropertyChanged(nameof(TableMessage));
                OnPropertyChanged(nameof(FechaOperacionActual));
                OnPropertyChanged(nameof(CardResumenInferior));
                FormMessage = "Datos sincronizados correctamente.";
            }
            catch (Exception ex)
            {
                FormMessage = $"Error al cargar personas: {ex.Message}";
            }
        }

        private void ActualizarTablaRegistrosAcceso()
        {
            TodosLosRegistrosAcceso.Clear();

            string filtro = FiltroTablaAccesos?.Trim() ?? string.Empty;

            var consulta = from acc in _accesosPersonaCache
                           join per in Personas on acc.PersonaId equals per.PersonaId
                           join tip in _tiposAccesoCache on acc.RegistroId equals tip.TipoRegistroId into tipJoin
                           from tipo in tipJoin.DefaultIfEmpty()
                           orderby acc.AccesoId ascending
                           select new RegistroAccesoConsolidadoItem(
                               acc.AccesoId,
                               acc.PersonaId,
                               per.NombreCompleto,
                               per.Ci,
                               per.TipoPersona,
                               acc.RegistroId,
                               tipo?.Nombre ?? $"Tipo #{acc.RegistroId}",
                               !string.IsNullOrWhiteSpace(per.UidTarjeta) ? per.UidTarjeta : "Sin UID",
                               per.Entidad.TarjetaEstado ? "Activo" : "Inactivo");

            if (!string.IsNullOrEmpty(filtro))
            {
                consulta = consulta.Where(x =>
                    x.NombreCompleto.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    x.Ci.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    x.TipoAccesoNombre.Contains(filtro, StringComparison.OrdinalIgnoreCase) ||
                    x.UidTarjeta.Contains(filtro, StringComparison.OrdinalIgnoreCase));
            }

            foreach (var fila in consulta)
            {
                TodosLosRegistrosAcceso.Add(fila);
            }

            OnPropertyChanged(nameof(ContadorRegistrosTablaLabel));
        }

        private void SincronizarMetodosPersonaSeleccionada(int personaId)
        {
            AccesosPersonaActual.Clear();

            var accesosDeEstaPersona = _accesosPersonaCache
                .Where(a => a.PersonaId == personaId)
                .ToList();

            foreach (var acc in accesosDeEstaPersona)
            {
                var tipo = _tiposAccesoCache.FirstOrDefault(t => t.TipoRegistroId == acc.RegistroId);
                string nombreTipo = tipo?.Nombre ?? $"Método #{acc.RegistroId}";
                bool estadoTipo = tipo?.Estado ?? true;

                AccesosPersonaActual.Add(new AccesoPersonaVisualItem(
                    acc.AccesoId, acc.RegistroId, acc.PersonaId, nombreTipo, estadoTipo));
            }

            OnPropertyChanged(nameof(TieneAccesosVinculados));
            OnPropertyChanged(nameof(NoTieneAccesosVinculados));
            OnPropertyChanged(nameof(ContadorAccesosPersonaLabel));

            var idsVinculados = accesosDeEstaPersona.Select(a => a.RegistroId).ToHashSet();
            if (idsVinculados.Count > 0)
            {
                foreach (var metodo in MetodosCredencial)
                    metodo.IsSelected = metodo.IsEnabled && idsVinculados.Contains(metodo.TipoRegistroId);
            }
            else
            {
                foreach (var metodo in MetodosCredencial)
                {
                    metodo.IsSelected = metodo.IsEnabled &&
                        (metodo.Nombre.Contains("RFID", StringComparison.OrdinalIgnoreCase) ||
                         metodo.Nombre.Contains("PIN", StringComparison.OrdinalIgnoreCase));
                }
            }

            OnPropertyChanged(nameof(CardResumenInferior));
        }

        private async Task CrearNuevoTipoAccesoAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(NuevoTipoAccesoNombre))
                {
                    CardMessage = "Escriba el nombre del nuevo método de acceso.";
                    return;
                }

                string nombreLimpio = NuevoTipoAccesoNombre.Trim();
                if (_tiposAccesoCache.Any(t => t.Nombre.Equals(nombreLimpio, StringComparison.OrdinalIgnoreCase)))
                {
                    CardMessage = $"El método '{nombreLimpio}' ya existe en dbo.TblTiposAcceso.";
                    return;
                }

                await _tiposAccesoDao.Crear(new TiposAcceso(0, nombreLimpio, true));

                MostrarFormNuevoTipo = false;
                NuevoTipoAccesoNombre = string.Empty;
                await CargarPersonasAsync();
                CardMessage = $"Método '{nombreLimpio}' registrado en dbo.TblTiposAcceso.";
            }
            catch (Exception ex)
            {
                CardMessage = $"Error al registrar tipo de acceso: {ex.Message}";
            }
        }

        private async Task EliminarAccesoIndividualAsync(object? param)
        {
            int accesoId = 0;
            string detalle = string.Empty;

            if (param is AccesoPersonaVisualItem itemChip)
            {
                accesoId = itemChip.AccesoId;
                detalle = $"{itemChip.NombreMetodo} de {SelectedCardPerson?.NombreCompleto}";
            }
            else if (param is RegistroAccesoConsolidadoItem itemTabla)
            {
                accesoId = itemTabla.AccesoId;
                detalle = $"{itemTabla.TipoAccesoNombre} de {itemTabla.NombreCompleto} (CI: {itemTabla.Ci})";
            }

            if (accesoId <= 0) return;

            try
            {
                await _accesoPersonaDao.Eliminar(accesoId);
                await CargarPersonasAsync();
                CardMessage = $"Acceso '{detalle}' eliminado correctamente.";
            }
            catch (Exception ex)
            {
                CardMessage = $"Error al revocar acceso: {ex.Message}";
            }
        }

        // =========================================================
        // FILTRAR TABLA PRINCIPAL POR TIPO DE PERSONA Y BÚSQUEDA
        // =========================================================
        private bool FiltrarPersonas(object item)
        {
            if (item is not PersonaVisualItem persona)
                return false;

            if (!string.IsNullOrWhiteSpace(SelectedTipoFiltro) && SelectedTipoFiltro != "Todos")
            {
                if (!persona.TipoPersona.Equals(SelectedTipoFiltro, StringComparison.OrdinalIgnoreCase))
                    return false;
            }

            if (string.IsNullOrWhiteSpace(SearchText))
                return true;

            string texto = SearchText.Trim();

            return persona.NombreCompleto.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || persona.Ci.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || persona.Correo.Contains(texto, StringComparison.OrdinalIgnoreCase)
                || persona.UidTarjeta.Contains(texto, StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // GUARDAR (CREAR O ACTUALIZAR) CON VALIDACIÓN DE DOMINIO
        // =========================================================
        private async Task GuardarPersonaAsync()
        {
            try
            {
                DateOnly fechaNac = FechaNacimiento.HasValue
                    ? DateOnly.FromDateTime(FechaNacimiento.Value)
                    : DateOnly.FromDateTime(DateTime.Today.AddYears(-18));

                var persona = new Persona(
                    personaId: _personaIdEdicion,
                    nombre: Nombre,
                    apellidos: Apellidos,
                    fechaNacimiento: fechaNac,
                    correo: Correo,
                    telefono: Telefono,
                    numeroCarnet: Ci,
                    sexo: Sexo,
                    tipoSangre: TipoSangre,
                    estado: _estadoEdicion,
                    fechaRegistro: _personaIdEdicion == 0 ? DateTime.Now : _fechaRegistroEdicion,
                    direccion: Direccion,
                    tipoPersona: TipoPersona,
                    tarjetaUid: _personaIdEdicion == 0 ? string.Empty : _tarjetaUidEdicion,
                    tarjetaPin: _personaIdEdicion == 0 ? string.Empty : _tarjetaPinEdicion,
                    tarjetaEstado: _personaIdEdicion == 0 ? false : _tarjetaEstadoEdicion
                );

                if (_personaIdEdicion == 0)
                {
                    int idCreado = await _personasDao.Crear(persona);

                    if (idCreado > 0)
                    {
                        foreach (var c in Contactos.Where(x => !string.IsNullOrWhiteSpace(x.Nombre)))
                        {
                            var contactoEntidad = new ContactoEmergencia(
                                0, idCreado, c.Nombre, c.Telefono, c.Relacion, c.Direccion);
                            await _contactoDao.Crear(contactoEntidad);
                        }
                    }

                    FormMessage = "Persona registrada correctamente en la base de datos.";
                }
                else
                {
                    await _personasDao.Actualizar(persona);
                    FormMessage = "Datos de la persona actualizados correctamente.";
                }

                LimpiarFormulario();
                await CargarPersonasAsync();
            }
            catch (ArgumentException ex)
            {
                FormMessage = ex.Message;
            }
            catch (Exception ex)
            {
                FormMessage = $"Error al guardar en el servidor: {ex.Message}";
            }
        }

        // =========================================================
        // ACCIONES DE TABLA: EDITAR, CAMBIAR ESTADO Y ELIMINAR
        // =========================================================
        private void CargarParaEdicion(PersonaVisualItem? item)
        {
            if (item == null) return;

            var p = item.Entidad;
            _personaIdEdicion = p.PersonaId;
            _fechaRegistroEdicion = p.FechaRegistro;
            _estadoEdicion = p.Estado;
            _tarjetaUidEdicion = p.TarjetaUid;
            _tarjetaPinEdicion = p.TarjetaPin;
            _tarjetaEstadoEdicion = p.TarjetaEstado;

            Nombre = p.Nombre;
            Apellidos = p.Apellidos;
            Ci = p.NumeroCarnet;
            Correo = p.Correo;
            Telefono = p.Telefono;
            Direccion = p.Direccion;
            Sexo = p.Sexo;
            TipoSangre = p.TipoSangre;
            TipoPersona = p.TipoPersona;
            FechaNacimiento = p.FechaNacimiento.ToDateTime(TimeOnly.MinValue);

            IsRegisterTab = true;
            FormMessage = $"Editando registro #{p.PersonaId}: {p.NombreCompleto()}";
        }

        private async Task AlternarEstadoPersonaAsync(PersonaVisualItem? item)
        {
            if (item == null) return;

            try
            {
                var p = item.Entidad;
                bool nuevoEstadoPersona = !p.Estado;

                var actualizada = new Persona(
                    p.PersonaId, p.Nombre, p.Apellidos, p.FechaNacimiento,
                    p.Correo, p.Telefono, p.NumeroCarnet, p.Sexo, p.TipoSangre,
                    nuevoEstadoPersona,
                    p.FechaRegistro, p.Direccion, p.TipoPersona,
                    p.TarjetaUid, p.TarjetaPin, p.TarjetaEstado);

                await _personasDao.Actualizar(actualizada);
                await CargarPersonasAsync();

                string textoEstado = nuevoEstadoPersona ? "Activo" : "Inactivo";
                FormMessage = $"Estado de {p.NombreCompleto()} cambiado a {textoEstado}.";
            }
            catch (Exception ex)
            {
                FormMessage = $"Error al cambiar estado de la persona: {ex.Message}";
            }
        }

        private async Task EliminarPersonaAsync(PersonaVisualItem? item)
        {
            if (item == null) return;

            var confirmacion = MessageBox.Show(
                $"¿Estás seguro de eliminar permanentemente a {item.NombreCompleto} (CI: {item.Ci})?",
                "Confirmar Eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion != MessageBoxResult.Yes)
                return;

            try
            {
                await _personasDao.Eliminar(item.PersonaId);
                await CargarPersonasAsync();
                FormMessage = $"Registro de {item.NombreCompleto} eliminado correctamente.";
            }
            catch (Exception ex)
            {
                FormMessage = $"No se pudo eliminar el registro: {ex.Message}";
            }
        }

        // =========================================================
        // MÉTODOS DE PESTAÑA 2: FILTRAR, SELECCIONAR Y ENROLAR TARJETA
        // =========================================================
        private void ActualizarListaBusquedaTarjeta()
        {
            PersonasPendientesTarjeta.Clear();

            if (string.IsNullOrWhiteSpace(CardPersonSearch))
            {
                foreach (var p in Personas.Where(x => !x.TieneTarjeta).Take(5))
                {
                    PersonasPendientesTarjeta.Add(p);
                }
            }
            else
            {
                string q = CardPersonSearch.Trim();
                var coincidencias = Personas.Where(x =>
                    x.Ci.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase))
                    .Take(6);

                foreach (var p in coincidencias)
                {
                    PersonasPendientesTarjeta.Add(p);
                }
            }
        }

        private void BuscarPersonaParaTarjeta()
        {
            if (string.IsNullOrWhiteSpace(CardPersonSearch))
            {
                CardMessage = "Escriba un CI o nombre para buscar.";
                return;
            }

            string q = CardPersonSearch.Trim();
            var encontrada = Personas.FirstOrDefault(x =>
                x.Ci.Equals(q, StringComparison.OrdinalIgnoreCase) ||
                x.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase));

            if (encontrada != null)
            {
                SelectedCardPerson = encontrada;
                CardMessage = $"Persona seleccionada: {encontrada.NombreCompleto}.";
            }
            else
            {
                CardMessage = $"No se encontró ninguna persona con '{q}'.";
            }
        }

        private async Task AsignarTarjetaAsync()
        {
            try
            {
                if (SelectedCardPerson == null)
                {
                    CardMessage = "Seleccione una persona antes de completar el enrolamiento.";
                    return;
                }

                var metodosSeleccionados = MetodosCredencial
                    .Where(m => m.IsSelected)
                    .ToList();

                if (metodosSeleccionados.Count == 0)
                {
                    CardMessage = "Seleccione al menos un método de credencial.";
                    return;
                }

                bool requiereRfid = metodosSeleccionados.Any(m =>
                    m.Nombre.Contains("RFID", StringComparison.OrdinalIgnoreCase) ||
                    m.Nombre.Contains("Tarjeta", StringComparison.OrdinalIgnoreCase));

                bool requierePin = metodosSeleccionados.Any(m =>
                    m.Nombre.Contains("PIN", StringComparison.OrdinalIgnoreCase));

                if (requiereRfid && string.IsNullOrWhiteSpace(UidTarjetaInput))
                {
                    CardMessage = "Ingrese el UID de la tarjeta RFID.";
                    return;
                }

                if (requierePin && string.IsNullOrWhiteSpace(PinInput))
                {
                    CardMessage = "Ingrese el PIN de seguridad.";
                    return;
                }

                var p = SelectedCardPerson.Entidad;
                bool tarjetaActiva = CardEstadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase);

                var conTarjeta = new Persona(
                    p.PersonaId, p.Nombre, p.Apellidos, p.FechaNacimiento,
                    p.Correo, p.Telefono, p.NumeroCarnet, p.Sexo, p.TipoSangre,
                    p.Estado, p.FechaRegistro, p.Direccion, p.TipoPersona,
                    UidTarjetaInput?.Trim().ToUpper() ?? string.Empty,
                    PinInput?.Trim() ?? string.Empty,
                    tarjetaActiva);

                await _personasDao.Actualizar(conTarjeta);

                var accesosActuales = (await _accesoPersonaDao.ObtenerTodos())
                    .Where(a => a.PersonaId == p.PersonaId)
                    .ToList();

                var idsSeleccionados = metodosSeleccionados
                    .Where(m => m.TipoRegistroId > 0)
                    .Select(m => m.TipoRegistroId)
                    .ToHashSet();

                foreach (int tipoId in idsSeleccionados)
                {
                    if (!accesosActuales.Any(a => a.RegistroId == tipoId))
                    {
                        await _accesoPersonaDao.Crear(new AccesoPersona(0, tipoId, p.PersonaId));
                    }
                }

                foreach (var accesoExistente in accesosActuales)
                {
                    if (!idsSeleccionados.Contains(accesoExistente.RegistroId))
                    {
                        await _accesoPersonaDao.Eliminar(accesoExistente.AccesoId);
                    }
                }

                await CargarPersonasAsync();

                string nombresMetodos = string.Join(" + ", metodosSeleccionados.Select(m => m.Nombre));
                CardMessage = $"Enrolamiento completado ({nombresMetodos}) para {p.NombreCompleto()}.";
            }
            catch (ArgumentException ex)
            {
                CardMessage = ex.Message;
            }
            catch (Exception ex)
            {
                CardMessage = $"Error al asignar tarjeta: {ex.Message}";
            }
        }

        private void LimpiarTarjeta()
        {
            SelectedCardPerson = null;
            CardPersonSearch = string.Empty;
            UidTarjetaInput = string.Empty;
            PinInput = string.Empty;
            CardEstadoSeleccionado = "Activo";

            foreach (var metodo in MetodosCredencial)
            {
                metodo.IsSelected = metodo.IsEnabled &&
                    (metodo.Nombre.Contains("RFID", StringComparison.OrdinalIgnoreCase) ||
                     metodo.Nombre.Contains("PIN", StringComparison.OrdinalIgnoreCase));
            }

            OnPropertyChanged(nameof(CardResumenInferior));
            CardMessage = "Busque y seleccione una persona para comenzar.";
        }

        // =========================================================
        // LIMPIAR FORMULARIO DE PERSONA
        // =========================================================
        private void LimpiarFormulario()
        {
            _personaIdEdicion = 0;
            _estadoEdicion = true;
            _fechaRegistroEdicion = DateTime.Now;
            _tarjetaUidEdicion = string.Empty;
            _tarjetaPinEdicion = string.Empty;
            _tarjetaEstadoEdicion = false;

            Nombre = string.Empty;
            Apellidos = string.Empty;
            Ci = string.Empty;
            Correo = string.Empty;
            Telefono = string.Empty;
            Direccion = string.Empty;

            FechaNacimiento = null;
            Sexo = "Femenino";
            TipoSangre = "O+";
            TipoPersona = "Estudiante";

            Contactos.Clear();
            Contactos.Add(new ContactoEmergenciaInput());

            FormMessage = "Formulario listo para nuevo registro.";
        }
    }

    public class TipoAccesoOpcionItem : ViewModelBase
    {
        public int TipoRegistroId { get; }
        public string Nombre { get; }
        public bool IsEnabled { get; }
        public string BadgeId => $"#{TipoRegistroId}";

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set => SetProperty(ref _isSelected, value);
        }

        public TipoAccesoOpcionItem(int tipoRegistroId, string nombre, bool isEnabled, bool isSelected)
        {
            TipoRegistroId = tipoRegistroId;
            Nombre = nombre;
            IsEnabled = isEnabled;
            _isSelected = isSelected;
        }
    }

    public sealed class AccesoPersonaVisualItem
    {
        public int AccesoId { get; }
        public int TipoRegistroId { get; }
        public int PersonaId { get; }
        public string NombreMetodo { get; }
        public bool Activo { get; }
        public string DetalleIds => $"lAcceso_id: {AccesoId}  •  lTRegistro_id: {TipoRegistroId}";

        public AccesoPersonaVisualItem(int accesoId, int tipoRegistroId, int personaId, string nombreMetodo, bool activo)
        {
            AccesoId = accesoId;
            TipoRegistroId = tipoRegistroId;
            PersonaId = personaId;
            NombreMetodo = nombreMetodo;
            Activo = activo;
        }
    }

    public sealed class RegistroAccesoConsolidadoItem
    {
        public int AccesoId { get; }
        public int PersonaId { get; }
        public string NombreCompleto { get; }
        public string Ci { get; }
        public string TipoPersona { get; }
        public int TipoRegistroId { get; }
        public string TipoAccesoNombre { get; }
        public string UidTarjeta { get; }
        public string EstadoCredencial { get; }

        public RegistroAccesoConsolidadoItem(
            int accesoId,
            int personaId,
            string nombreCompleto,
            string ci,
            string tipoPersona,
            int tipoRegistroId,
            string tipoAccesoNombre,
            string uidTarjeta,
            string estadoCredencial)
        {
            AccesoId = accesoId;
            PersonaId = personaId;
            NombreCompleto = nombreCompleto;
            Ci = ci;
            TipoPersona = tipoPersona;
            TipoRegistroId = tipoRegistroId;
            TipoAccesoNombre = tipoAccesoNombre;
            UidTarjeta = uidTarjeta;
            EstadoCredencial = estadoCredencial;
        }
    }

    // CLASE AUXILIAR PARA CAPTURAR LOS TEXTBOX DE CONTACTO EN LA UI
    public class ContactoEmergenciaInput : ViewModelBase
    {
        private string _nombre = string.Empty;
        public string Nombre { get => _nombre; set => SetProperty(ref _nombre, value); }

        private string _telefono = string.Empty;
        public string Telefono { get => _telefono; set => SetProperty(ref _telefono, value); }

        private string _relacion = string.Empty;
        public string Relacion { get => _relacion; set => SetProperty(ref _relacion, value); }

        private string _direccion = string.Empty;
        public string Direccion { get => _direccion; set => SetProperty(ref _direccion, value); }
    }
}