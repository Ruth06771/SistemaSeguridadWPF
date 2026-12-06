
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class InfraestructuraPage : UserControl
    {
        public InfraestructuraPage()
        {
            InitializeComponent();

            MostrarEdificios();
        }

        // EDIFICIOS Y PISOS

        private void MostrarEdificios()
        {
            SubPageContent.Content = new EdificiosPisosPage();

            ActivarBoton(BtnEdificios);
        }

        // LABORATORIOS Y AULAS

        private void MostrarLaboratorios()
        {
            SubPageContent.Content = new LaboratoriosAulasPage();

            ActivarBoton(BtnLaboratorios);
        }

        // DISPOSITIVOS Y LECTORES

        private void MostrarDispositivos()
        {
            SubPageContent.Content = new DispositivosLectoresPage();
            ActivarBoton(BtnDispositivos);
        }

        // CAMBIAR ESTILO DE SUBPESTAÑA ACTIVA

        private void ActivarBoton(Button seleccionado)
        {
            Button[] botones =
            {
                BtnEdificios,
                BtnLaboratorios,
                BtnDispositivos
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

        // EVENTOS

        private void BtnEdificios_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarEdificios();
        }

        private void BtnLaboratorios_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarLaboratorios();
        }

        private void BtnDispositivos_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarDispositivos();
        }
    }
}
