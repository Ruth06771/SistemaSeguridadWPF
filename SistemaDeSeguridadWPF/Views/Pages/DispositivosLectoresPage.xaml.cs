using System.Windows;
using System.Windows.Controls;
using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class DispositivosLectoresPage : UserControl
    {
        private readonly DispositivosLectoresViewModel _viewModel;

        public DispositivosLectoresPage()
        {
            InitializeComponent();

            _viewModel = new DispositivosLectoresViewModel(
                new LectoresApiDao(),
                new AreaApiDao(),
                new EdificioApiDao(),
                new PisosApiDao()
            );

            DataContext = _viewModel;
            Loaded += DispositivosLectoresPage_Loaded;
        }

        private async void DispositivosLectoresPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }
    }
}