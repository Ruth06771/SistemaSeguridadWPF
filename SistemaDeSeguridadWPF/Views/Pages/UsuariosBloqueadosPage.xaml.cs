using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class UsuariosBloqueadosPage : UserControl
    {
        private readonly UsuariosBloqueadosViewModel _viewModel;

        public UsuariosBloqueadosPage()
        {
            InitializeComponent();

            _viewModel = new UsuariosBloqueadosViewModel(
                new BloqueadosApiDao(),
                new PersonasApiDao()
            );

            DataContext = _viewModel;
            Loaded += UsuariosBloqueadosPage_Loaded;
        }

        private async void UsuariosBloqueadosPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void TabBitacora_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new BitacoraAuditoriaPage();
            }
        }

        private void TabAlertasMonitoreo_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new AlertasMonitoreoPage();
            }
        }
    }
}