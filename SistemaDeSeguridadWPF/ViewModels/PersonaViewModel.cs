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
    public class PersonasViewModel : ViewModelBase
    {
        private readonly IPersonasDao _personasDao;
        private readonly IContactoEmergenciaDao _contactoDao;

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

        public string CardResumenInferior => SelectedCardPerson != null
            ? $"Se asociará UID: {(string.IsNullOrWhiteSpace(UidTarjetaInput) ? "---" : UidTarjetaInput.Trim().ToUpper())} a {SelectedCardPerson.NombreCompleto} (CI: {SelectedCardPerson.Ci})"
            : "Seleccione una persona de la lista o búsquela por CI / Nombre.";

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

        private string _cardMessage = "Seleccione una persona y complete los datos.";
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

        // =========================================================
        // CONSTRUCTOR CON INYECCIÓN DE DEPENDENCIAS
        // =========================================================
        public PersonasViewModel(IPersonasDao personasDao, IContactoEmergenciaDao contactoDao)
        {
            _personasDao = personasDao ?? throw new ArgumentNullException(nameof(personasDao));
            _contactoDao = contactoDao ?? throw new ArgumentNullException(nameof(contactoDao));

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

                Personas.Clear();
                foreach (var entidad in lista)
                {
                    Personas.Add(new PersonaVisualItem(entidad));
                }

                PersonasView.Refresh();
                ActualizarListaBusquedaTarjeta();

                if (SelectedCardPerson == null && Personas.Count > 0)
                {
                    SelectedCardPerson = PersonasPendientesTarjeta.FirstOrDefault() ?? Personas.First();
                }
                else if (SelectedCardPerson != null)
                {
                    SelectedCardPerson = Personas.FirstOrDefault(x => x.PersonaId == SelectedCardPerson.PersonaId);
                }

                OnPropertyChanged(nameof(TotalPersonasLabel));
                OnPropertyChanged(nameof(TableMessage));
                OnPropertyChanged(nameof(FechaOperacionActual));
                FormMessage = "Datos sincronizados correctamente.";
            }
            catch (Exception ex)
            {
                FormMessage = $"Error al cargar personas: {ex.Message}";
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

                if (string.IsNullOrWhiteSpace(UidTarjetaInput))
                {
                    CardMessage = "Ingrese el UID de la tarjeta RFID.";
                    return;
                }

                var p = SelectedCardPerson.Entidad;
                bool tarjetaActiva = CardEstadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase);

                var conTarjeta = new Persona(
                    p.PersonaId, p.Nombre, p.Apellidos, p.FechaNacimiento,
                    p.Correo, p.Telefono, p.NumeroCarnet, p.Sexo, p.TipoSangre,
                    p.Estado, p.FechaRegistro, p.Direccion, p.TipoPersona,
                    UidTarjetaInput.Trim().ToUpper(),
                    PinInput?.Trim() ?? string.Empty,
                    tarjetaActiva);

                await _personasDao.Actualizar(conTarjeta);
                await CargarPersonasAsync();

                CardMessage = $"Tarjeta {UidTarjetaInput.Trim().ToUpper()} vinculada correctamente a {p.NombreCompleto()}.";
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
            CardPersonSearch = string.Empty;
            UidTarjetaInput = string.Empty;
            PinInput = string.Empty;
            CardEstadoSeleccionado = "Activo";
            CardMessage = "Campos de credencial limpiados.";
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