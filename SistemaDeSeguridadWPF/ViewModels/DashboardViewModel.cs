
using SistemaDeSeguridadWPF.MVVM;
using System.Collections.ObjectModel;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class DashboardViewModel : ViewModelBase
    {
        // ESTADÍSTICAS

        private string _alertasActivas = "3";
        public string AlertasActivas
        {
            get => _alertasActivas;
            set => SetProperty(ref _alertasActivas, value);
        }

        private string _accesosDenegados = "12";
        public string AccesosDenegados
        {
            get => _accesosDenegados;
            set => SetProperty(ref _accesosDenegados, value);
        }

        private string _accesosTotales = "342";
        public string AccesosTotales
        {
            get => _accesosTotales;
            set => SetProperty(ref _accesosTotales, value);
        }

        private string _laboratoriosOcupados = "4 / 6";
        public string LaboratoriosOcupados
        {
            get => _laboratoriosOcupados;
            set => SetProperty(ref _laboratoriosOcupados, value);
        }

        // COLECCIONES

        public ObservableCollection<LaboratorioDashboardItem> Laboratorios
        {
            get;
            set;
        }

        public ObservableCollection<AccesoDashboardItem> UltimosAccesos
        {
            get;
            set;
        }

        // CONSTRUCTOR

        public DashboardViewModel()
        {
            Laboratorios = new ObservableCollection<LaboratorioDashboardItem>();

            UltimosAccesos = new ObservableCollection<AccesoDashboardItem>();
        }
    }

    // MODELOS DE PRESENTACIÓN TEMPORALES

    public class LaboratorioDashboardItem
    {
        public string Area { get; set; } = "";
        public string Estado { get; set; } = "";
        public string Materia { get; set; } = "";
        public string Docente { get; set; } = "";
        public string Capacidad { get; set; } = "";
    }

    public class AccesoDashboardItem
    {
        public string Usuario { get; set; } = "";
        public string FechaHora { get; set; } = "";
        public string Aula { get; set; } = "";
        public string Resultado { get; set; } = "";
    }
}
