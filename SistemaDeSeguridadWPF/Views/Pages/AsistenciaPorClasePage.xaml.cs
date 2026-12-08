using SistemaDeSeguridadWPF.ViewModels;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class AsistenciaPorClasePage : UserControl
    {
        private readonly AsistenciaPorClaseViewModel _viewModel;
        private bool _cargaInicialEjecutada;

        public event RoutedEventHandler? NavegarHistorialAccesos;
        public event RoutedEventHandler? NavegarAsistenciaClase;
        public event RoutedEventHandler? NavegarReservasEspeciales;

        public AsistenciaPorClasePage()
        {
            InitializeComponent();
            _viewModel = new AsistenciaPorClaseViewModel();
            DataContext = _viewModel;

            Loaded += AsistenciaPorClasePage_Loaded;
            IsVisibleChanged += AsistenciaPorClasePage_IsVisibleChanged;
        }

        private async void AsistenciaPorClasePage_Loaded(object sender, RoutedEventArgs e)
        {
            await AsegurarDatosInicialesAsync();
        }

        private async void AsistenciaPorClasePage_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.NewValue is true)
            {
                await AsegurarDatosInicialesAsync();
            }
        }

        public async Task AsegurarDatosInicialesAsync()
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            if (!_cargaInicialEjecutada || _viewModel.GruposAcademicosFiltrados.Count == 0)
            {
                _cargaInicialEjecutada = true;
                await _viewModel.CargarGruposAcademicosAsync();
            }
        }

        private void BtnHistorialAccesos_Click(object sender, RoutedEventArgs e)
        {
            if (NavegarHistorialAccesos != null)
            {
                NavegarHistorialAccesos.Invoke(this, e);
                return;
            }

            NavegarDirecto(new HistorialAccesosPage());
        }

        private void BtnAsistenciaClase_Click(object sender, RoutedEventArgs e)
            => NavegarAsistenciaClase?.Invoke(this, e);

        private void BtnReservasEspeciales_Click(object sender, RoutedEventArgs e)
        {
            if (NavegarReservasEspeciales != null)
            {
                NavegarReservasEspeciales.Invoke(this, e);
                return;
            }

            NavegarDirecto(new ReservasEspecialesPage());
        }

        private void NavegarDirecto(UserControl destino)
        {
            DependencyObject? actual = VisualTreeHelper.GetParent(this);
            while (actual != null)
            {
                if (actual is Frame frame)
                {
                    frame.Navigate(destino);
                    return;
                }

                if (actual is ContentControl contentControl && actual is not UserControl)
                {
                    contentControl.Content = destino;
                    return;
                }

                actual = VisualTreeHelper.GetParent(actual);
            }
        }
    }
}