using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class UsuariosRolesPage : UserControl
    {
        private readonly UsuariosRolesViewModel _viewModel;

        public UsuariosRolesPage()
        {
            InitializeComponent();

            _viewModel = new UsuariosRolesViewModel(
                new UsuariosApiDao(),
                new PersonasApiDao(),
                new PerfilesApiDao()
            );

            DataContext = _viewModel;
            Loaded += UsuariosRolesPage_Loaded;
        }

        private async void UsuariosRolesPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void TxtBuscarPersona_GotFocus(object sender, RoutedEventArgs e)
        {
            _viewModel.FiltrarPersonasLista(abrirDropdown: true);
        }

        private void TabPerfilesRoles_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new PerfilesRolesPage();
            }
        }
    }
}