
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class HorariosClasesPage : UserControl
    {
        // ==========================================
        // DATOS DE DEMOSTRACIÓN DE LA VISTA
        // ==========================================

        private readonly ObservableCollection<HorarioDemoItem>
            _horariosDemo = new ObservableCollection<HorarioDemoItem>();

        private ICollectionView? _vistaHorarios;

        private string _diaSeleccionado = "Lunes";

        private HorarioDemoItem? _horarioEnEdicion;

        public HorariosClasesPage()
        {
            InitializeComponent();

            CargarDatosDemo();

            _vistaHorarios =
                CollectionViewSource.GetDefaultView(_horariosDemo);

            _vistaHorarios.Filter = FiltrarHorario;

            DgHorarios.ItemsSource = _vistaHorarios;

            SeleccionarDia("Lunes");

            ActualizarContadores();
        }

        // ==========================================
        // CARGAR REGISTROS FICTICIOS
        // ==========================================

        private void CargarDatosDemo()
        {
            _horariosDemo.Add(new HorarioDemoItem
            {
                Dia = "Lunes",
                Edificio = "Edificio A",
                Aula = "L-301 (Redes)",
                Piso = "Piso 3",
                Materia = "Ciberseguridad I",
                Grupo = "G1",
                Docente = "Ing. Carlos Mendoza",
                HoraInicio = "08:00",
                HoraFin = "10:00"
            });

            _horariosDemo.Add(new HorarioDemoItem
            {
                Dia = "Martes",
                Edificio = "Edificio A",
                Aula = "L-302 (Hardware)",
                Piso = "Piso 3",
                Materia = "Sistemas Operativos",
                Grupo = "G2",
                Docente = "Dra. Elena Rojas",
                HoraInicio = "10:00",
                HoraFin = "12:00"
            });

            _horariosDemo.Add(new HorarioDemoItem
            {
                Dia = "Jueves",
                Edificio = "Edificio B",
                Aula = "L-204 (Software)",
                Piso = "Piso 2",
                Materia = "Redes Avanzadas",
                Grupo = "G1",
                Docente = "MSc. Luis Torres",
                HoraInicio = "14:00",
                HoraFin = "16:00"
            });
        }

        // ==========================================
        // FILTRAR REGISTROS
        // ==========================================

        private bool FiltrarHorario(object elemento)
        {
            if (elemento is not HorarioDemoItem horario)
                return false;

            string busqueda =
                TxtBuscarHorario?.Text?.Trim() ?? "";

            string diaFiltro =
                ObtenerContenido(CmbFiltroDia);

            bool coincideBusqueda =
                string.IsNullOrWhiteSpace(busqueda) ||
                horario.Materia.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||
                horario.Aula.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||
                horario.Docente.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||
                horario.Edificio.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase) ||
                horario.Grupo.Contains(
                    busqueda,
                    StringComparison.OrdinalIgnoreCase);

            bool coincideDia =
                string.IsNullOrWhiteSpace(diaFiltro) ||
                diaFiltro == "Todos los días" ||
                horario.Dia == diaFiltro;

            return coincideBusqueda && coincideDia;
        }

        private void TxtBuscarHorario_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            RefrescarVista();
        }

        private void CmbFiltroDia_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            RefrescarVista();
        }

        private void RefrescarVista()
        {
            if (_vistaHorarios == null)
                return;

            _vistaHorarios.Refresh();

            ActualizarContadores();
        }

        // ==========================================
        // ACTUALIZAR CONTADORES
        // ==========================================

        private void ActualizarContadores()
        {
            if (DgHorarios == null)
                return;

            TxtTotalHorarios.Text =
                $"Total: {_horariosDemo.Count} registros de prueba";

            TxtResumenHorarios.Text =
                $"Mostrando {DgHorarios.Items.Count} de " +
                $"{_horariosDemo.Count} registros de demostración";
        }

        // ==========================================
        // SELECCIÓN DE DÍAS
        // ==========================================

        private void Dia_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button boton &&
                boton.Tag is string dia)
            {
                SeleccionarDia(dia);
            }
        }

        private void SeleccionarDia(string dia)
        {
            _diaSeleccionado = dia;

            Button[] botones =
            {
                BtnLunes,
                BtnMartes,
                BtnMiercoles,
                BtnJueves,
                BtnViernes,
                BtnSabado
            };

            foreach (Button boton in botones)
            {
                bool seleccionado =
                    boton.Tag?.ToString() == dia;

                boton.Background =
                    seleccionado
                    ? new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(0, 220, 229))
                    : new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(13, 20, 30));

                boton.Foreground =
                    seleccionado
                    ? new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(7, 19, 26))
                    : new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(170, 184, 202));

                boton.BorderBrush =
                    seleccionado
                    ? new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(0, 220, 229))
                    : new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(53, 66, 84));
            }
        }

        // ==========================================
        // AGREGAR / ACTUALIZAR DETALLE
        // ==========================================

        private void BtnAgregarDetalle_Click(
            object sender,
            RoutedEventArgs e)
        {
            string horaInicio = TxtHoraInicio.Text.Trim();
            string horaFin = TxtHoraFin.Text.Trim();

            if (!TimeSpan.TryParse(horaInicio, out TimeSpan inicio) ||
                !TimeSpan.TryParse(horaFin, out TimeSpan fin))
            {
                MessageBox.Show(
                    "Introduce las horas con formato HH:mm.",
                    "Horario inválido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (fin <= inicio)
            {
                MessageBox.Show(
                    "La hora de finalización debe ser posterior a la hora de inicio.",
                    "Rango horario inválido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(TxtGrupo.Text))
            {
                MessageBox.Show(
                    "Introduce el grupo correspondiente.",
                    "Campo obligatorio",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                TxtGrupo.Focus();
                return;
            }

            var nuevoHorario = new HorarioDemoItem
            {
                Dia = _diaSeleccionado,
                Edificio = ObtenerContenido(CmbEdificio),
                Aula = ObtenerContenido(CmbAula),
                Piso = ObtenerContenido(CmbPiso),
                Materia = ObtenerContenido(CmbMateria),
                Grupo = TxtGrupo.Text.Trim(),
                Docente = ObtenerContenido(CmbDocente),
                HoraInicio = horaInicio,
                HoraFin = horaFin
            };

            if (_horarioEnEdicion != null)
            {
                // ACTUALIZAR SOLO EL REGISTRO LOCAL

                _horarioEnEdicion.Dia = nuevoHorario.Dia;
                _horarioEnEdicion.Edificio = nuevoHorario.Edificio;
                _horarioEnEdicion.Aula = nuevoHorario.Aula;
                _horarioEnEdicion.Piso = nuevoHorario.Piso;
                _horarioEnEdicion.Materia = nuevoHorario.Materia;
                _horarioEnEdicion.Grupo = nuevoHorario.Grupo;
                _horarioEnEdicion.Docente = nuevoHorario.Docente;
                _horarioEnEdicion.HoraInicio = nuevoHorario.HoraInicio;
                _horarioEnEdicion.HoraFin = nuevoHorario.HoraFin;

                _horarioEnEdicion = null;

                BtnAgregarDetalle.Content = "＋  Agregar Detalle";
            }
            else
            {
                // AGREGAR SOLO A LA COLECCIÓN DE PRUEBA

                _horariosDemo.Add(nuevoHorario);
            }

            RefrescarVista();

            MessageBox.Show(
                "El horario se actualizó en los datos de demostración.\n\n" +
                "Todavía no se ha guardado en el backend.",
                "UEB SECURITY",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            BtnCancelarDetalle_Click(sender, e);
        }

        // ==========================================
        // CANCELAR / LIMPIAR FORMULARIO
        // ==========================================

        private void BtnCancelarDetalle_Click(
            object sender,
            RoutedEventArgs e)
        {
            _horarioEnEdicion = null;

            SeleccionarDia("Lunes");

            TxtHoraInicio.Text = "08:00";
            TxtHoraFin.Text = "10:00";

            TxtGrupo.Text = "G1 - Mañana";

            CmbEdificio.SelectedIndex = 0;
            CmbPiso.SelectedIndex = 0;
            CmbAula.SelectedIndex = 0;
            CmbMateria.SelectedIndex = 0;
            CmbDocente.SelectedIndex = 0;

            BtnAgregarDetalle.Content = "＋  Agregar Detalle";
        }

        // ==========================================
        // EDITAR REGISTRO DE DEMOSTRACIÓN
        // ==========================================

        private void BtnEditarHorario_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag is not HorarioDemoItem horario)
                return;

            _horarioEnEdicion = horario;

            SeleccionarDia(horario.Dia);

            SeleccionarCombo(CmbEdificio, horario.Edificio);
            SeleccionarCombo(CmbPiso, horario.Piso);
            SeleccionarCombo(CmbAula, horario.Aula);
            SeleccionarCombo(CmbMateria, horario.Materia);
            SeleccionarCombo(CmbDocente, horario.Docente);

            TxtGrupo.Text = horario.Grupo;
            TxtHoraInicio.Text = horario.HoraInicio;
            TxtHoraFin.Text = horario.HoraFin;

            BtnAgregarDetalle.Content = "✓  Actualizar Detalle";

            TxtGrupo.Focus();
        }

        // ==========================================
        // ELIMINAR REGISTRO DE DEMOSTRACIÓN
        // ==========================================

        private void BtnEliminarHorario_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button boton ||
                boton.Tag is not HorarioDemoItem horario)
                return;

            MessageBoxResult respuesta = MessageBox.Show(
                $"¿Deseas eliminar el horario de {horario.Materia}?\n\n" +
                "Esta acción solo afectará los datos de demostración.",
                "Eliminar horario de prueba",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            _horariosDemo.Remove(horario);

            if (_horarioEnEdicion == horario)
            {
                _horarioEnEdicion = null;
                BtnAgregarDetalle.Content = "＋  Agregar Detalle";
            }

            RefrescarVista();
        }

        // ==========================================
        // UTILIDADES PARA COMBOBOX
        // ==========================================

        private string ObtenerContenido(ComboBox combo)
        {
            if (combo.SelectedItem is ComboBoxItem item)
                return item.Content?.ToString() ?? "";

            return combo.Text;
        }

        private void SeleccionarCombo(
            ComboBox combo,
            string valor)
        {
            foreach (ComboBoxItem item in combo.Items)
            {
                string contenido = item.Content?.ToString() ?? "";

                if (contenido == valor ||
                    contenido.StartsWith(
                        valor,
                        StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedItem = item;
                    return;
                }
            }
        }
    }

    // ==============================================
    // MODELO EXCLUSIVO DE DEMOSTRACIÓN DE LA VISTA
    // NO ES UNA ENTIDAD DEL BACKEND
    // ==============================================

    public sealed class HorarioDemoItem
    {
        public string Dia { get; set; } = "";
        public string Edificio { get; set; } = "";
        public string Aula { get; set; } = "";
        public string Piso { get; set; } = "";
        public string Materia { get; set; } = "";
        public string Grupo { get; set; } = "";
        public string Docente { get; set; } = "";
        public string HoraInicio { get; set; } = "";
        public string HoraFin { get; set; } = "";

        public string HorarioTexto =>
            $"{HoraInicio} - {HoraFin}";

        public string DiaCorto => Dia switch
        {
            "Lunes" => "Lun",
            "Martes" => "Mar",
            "Miércoles" => "Mié",
            "Jueves" => "Jue",
            "Viernes" => "Vie",
            "Sábado" => "Sáb",
            _ => Dia
        };
    }
}
