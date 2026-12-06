using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class AsistenciaPorClasePage : UserControl
    {
        public event RoutedEventHandler? NavegarHistorialAccesos;
        public event RoutedEventHandler? NavegarAsistenciaClase;
        public event RoutedEventHandler? NavegarReservasEspeciales;

        public AsistenciaPorClasePage()
        {
            InitializeComponent();
        }

        private void BtnHistorialAccesos_Click(object sender, RoutedEventArgs e)
            => NavegarHistorialAccesos?.Invoke(this, e);

        private void BtnAsistenciaClase_Click(object sender, RoutedEventArgs e)
            => NavegarAsistenciaClase?.Invoke(this, e);

        private void BtnReservasEspeciales_Click(object sender, RoutedEventArgs e)
            => NavegarReservasEspeciales?.Invoke(this, e);
    }
}