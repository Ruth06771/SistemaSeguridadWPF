using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using SistemaDeSeguridadWPF.Views.Windows;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class PerfilesRolesPage : UserControl
    {
        private readonly PerfilesRolesViewModel _viewModel;

        public PerfilesRolesPage()
        {
            InitializeComponent();

            _viewModel = new PerfilesRolesViewModel(
                new PerfilesApiDao(),
                new ModulosApiDao(),
                new PermisosApiDao()
            );

            DataContext = _viewModel;
            Loaded += PerfilesRolesPage_Loaded;
        }

        private async void PerfilesRolesPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarTodoAsync();
        }

        private void TabCuentasUsuario_Click(object sender, RoutedEventArgs e)
        {
            if (Window.GetWindow(this) is MainWindow main)
            {
                main.ContentArea.Content = new UsuariosRolesPage();
            }
        }
    }
}