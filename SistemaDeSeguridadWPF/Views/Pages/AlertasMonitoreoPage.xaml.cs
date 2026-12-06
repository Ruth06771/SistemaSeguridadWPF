using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class AlertasMonitoreoPage : UserControl
    {
        private readonly AlertasMonitoreoViewModel _viewModel;

        public AlertasMonitoreoPage()
        {
            InitializeComponent();

            _viewModel = new AlertasMonitoreoViewModel(
                new CentroAlertasApiDao(),
                new RegistroAccesosApiDao(),
                new AreaApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao()
            );

            DataContext = _viewModel;
            Loaded += AlertasMonitoreoPage_Loaded;
        }

        private async void AlertasMonitoreoPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void TabUsuariosBloqueados_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new UsuariosBloqueadosPage();
            }
        }

        private void TabBitacora_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new BitacoraAuditoriaPage();
            }
        }
    }
}