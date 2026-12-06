using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class HistorialAccesosPage : UserControl
    {
        private readonly HistorialAccesosViewModel _viewModel;

        public event RoutedEventHandler? NavegarHistorialAccesos;
        public event RoutedEventHandler? NavegarAsistenciaClase;
        public event RoutedEventHandler? NavegarReservasEspeciales;

        public HistorialAccesosPage()
        {
            InitializeComponent();

            _viewModel = new HistorialAccesosViewModel(
                new RegistroAccesosApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao(),
                new AreaApiDao(),
                new EdificioApiDao()
            );

            DataContext = _viewModel;
            Loaded += HistorialAccesosPage_Loaded;
        }

        private async void HistorialAccesosPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        private void BtnHistorialAccesos_Click(object sender, RoutedEventArgs e)
            => NavegarHistorialAccesos?.Invoke(this, e);

        private void BtnAsistenciaClase_Click(object sender, RoutedEventArgs e)
            => NavegarAsistenciaClase?.Invoke(this, e);

        private void BtnReservasEspeciales_Click(object sender, RoutedEventArgs e)
            => NavegarReservasEspeciales?.Invoke(this, e);
    }
}