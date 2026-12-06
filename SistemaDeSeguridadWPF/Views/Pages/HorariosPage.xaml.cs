
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class HorariosPage : UserControl
    {
        public HorariosPage()
        {
            InitializeComponent();

            MostrarHorariosClases();
        }

        // =====================================
        // CARGAR SUBPÁGINAS
        // =====================================

        private void MostrarHorariosClases()
        {
            HorarioSubPageContent.Content =
                new HorariosClasesPage();

            ActivarBoton(BtnHorariosClases);
        }

        private void MostrarMaterias()
        {
            HorarioSubPageContent.Content =
                new MateriasAsignaturasPage();

            ActivarBoton(BtnMaterias);
        }

        private void MostrarReservas()
        {
            HorarioSubPageContent.Content =
                new ReservasExtraordinariasPage();

            ActivarBoton(BtnReservas);
        }

        // =====================================
        // CAMBIAR ESTILO DE SUBPESTAÑA
        // =====================================

        private void ActivarBoton(Button seleccionado)
        {
            Button[] botones =
            {
                BtnHorariosClases,
                BtnMaterias,
                BtnReservas
            };

            foreach (Button boton in botones)
            {
                boton.Foreground =
                    (Brush)FindResource("SecondaryTextBrush");

                boton.BorderBrush = Brushes.Transparent;
            }

            seleccionado.Foreground =
                (Brush)FindResource("AccentBrush");

            seleccionado.BorderBrush =
                (Brush)FindResource("AccentBrush");
        }

        // =====================================
        // EVENTOS
        // =====================================

        private void BtnHorariosClases_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarHorariosClases();
        }

        private void BtnMaterias_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarMaterias();
        }

        private void BtnReservas_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarReservas();
        }
    }
}
