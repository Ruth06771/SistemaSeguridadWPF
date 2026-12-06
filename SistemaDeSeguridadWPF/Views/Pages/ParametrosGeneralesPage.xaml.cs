using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class ParametrosGeneralesPage : UserControl
    {
        private readonly ParametrosGeneralesViewModel _viewModel;
        private static readonly Regex _soloDigitosRegex = new("[^0-9]+");

        public ParametrosGeneralesPage()
        {
            InitializeComponent();

            _viewModel = new ParametrosGeneralesViewModel(
                new ConfiguracionSistemaApiDao(),
                new UsuariosApiDao()
            );

            DataContext = _viewModel;
            Loaded += ParametrosGeneralesPage_Loaded;
        }

        private async void ParametrosGeneralesPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void SoloNumeros_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = _soloDigitosRegex.IsMatch(e.Text);
        }

        private void TabNotificaciones_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                // Si ya tienes NotificacionesAlertasPage, cámbialo aquí:
                // main.ContentArea.Content = new NotificacionesAlertasPage();
            }
        }

        private void TabRespaldos_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                // Si ya tienes RespaldosSistemaPage, cámbialo aquí:
                // main.ContentArea.Content = new RespaldosSistemaPage();
            }
        }
    }
}