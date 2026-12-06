using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class BitacoraAuditoriaPage : UserControl
    {
        private readonly BitacoraAuditoriaViewModel _viewModel;

        public BitacoraAuditoriaPage()
        {
            InitializeComponent();

            _viewModel = new BitacoraAuditoriaViewModel(
                new LogsSistemasApiDao(),
                new UsuariosApiDao(),
                new PersonasApiDao(),
                new PerfilesApiDao()
            );

            DataContext = _viewModel;
            Loaded += BitacoraAuditoriaPage_Loaded;
        }

        private async void BitacoraAuditoriaPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void TabAlertasMonitoreo_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new AlertasMonitoreoPage();
            }
        }

        private void TabUsuariosBloqueados_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new UsuariosBloqueadosPage();
            }
        }
    }
}