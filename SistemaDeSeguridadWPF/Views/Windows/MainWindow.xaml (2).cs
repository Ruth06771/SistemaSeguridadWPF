using System.Windows;
using SistemaDeSeguridadWPF.Views.Pages;

namespace SistemaDeSeguridadWPF.Views.Windows
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Conectar eventos de navegación
            MainNavigation.InicioClick += MainNavigation_InicioClick;
            MainNavigation.PersonasClick += MainNavigation_PersonasClick;
            MainNavigation.InfraestructuraClick += MainNavigation_InfraestructuraClick;
            MainNavigation.HorariosClick += MainNavigation_HorariosClick;
            MainNavigation.UsuariosRolesClick += MainNavigation_UsuariosRolesClick;
            MainNavigation.SeguridadClick += MainNavigation_SeguridadClick;
            MainNavigation.ReportesClick += MainNavigation_ReportesClick;
            MainNavigation.ConfiguracionClick += MainNavigation_ConfiguracionClick;

            // Página inicial
            MostrarDashboard();
        }

        private void MainNavigation_InicioClick(object sender, RoutedEventArgs e)
        {
            MostrarDashboard();
        }

        private void MainNavigation_PersonasClick(object sender, RoutedEventArgs e)
        {
            MostrarPersonas();
        }

        private void MainNavigation_InfraestructuraClick(object sender, RoutedEventArgs e)
        {
            MostrarInfraestructura();
        }

        private void MainNavigation_HorariosClick(object sender, RoutedEventArgs e)
        {
            MostrarHorarios();
        }

        private void MainNavigation_UsuariosRolesClick(object sender, RoutedEventArgs e)
        {
            MostrarUsuarioRoles();
        }

        private void MainNavigation_SeguridadClick(object sender, RoutedEventArgs e)
        {
            MostrarSeguridad();
        }

        private void MainNavigation_ReportesClick(object sender, RoutedEventArgs e)
        {
            MostrarReportes();
        }

        private void MainNavigation_ConfiguracionClick(object sender, RoutedEventArgs e)
        {
            MostrarConfiguracion();
        }

        private void MostrarDashboard()
        {
            ContentArea.Content = new DashboardPage();
        }

        private void MostrarPersonas()
        {
            ContentArea.Content = new PersonasPage();
        }

        private void MostrarInfraestructura()
        {
            ContentArea.Content = new InfraestructuraPage();
        }

        private void MostrarHorarios()
        {
            ContentArea.Content = new HorariosPage();
        }

        private void MostrarUsuarioRoles()
        {
            ContentArea.Content = new UsuariosRolesPage();
        }

        private void MostrarSeguridad()
        {
            ContentArea.Content = new BitacoraAuditoriaPage();
        }

        // ==========================================================
        // MÓDULO DE REPORTES (3 VISTAS CONECTADAS)
        // ==========================================================
        private void MostrarReportes()
        {
            MostrarHistorialAccesos();
        }

        private void MostrarHistorialAccesos()
        {
            var vista = new HistorialAccesosPage();
            vista.NavegarAsistenciaClase += (s, e) => MostrarAsistenciaPorClase();
            vista.NavegarReservasEspeciales += (s, e) => MostrarReservasEspeciales();
            ContentArea.Content = vista;
        }

        private void MostrarAsistenciaPorClase()
        {
            var vista = new AsistenciaPorClasePage();
            vista.NavegarHistorialAccesos += (s, e) => MostrarHistorialAccesos();
            vista.NavegarReservasEspeciales += (s, e) => MostrarReservasEspeciales();
            ContentArea.Content = vista;
        }

        private void MostrarReservasEspeciales()
        {
            var vista = new ReservasEspecialesPage();
            vista.NavegarHistorialAccesos += (s, e) => MostrarHistorialAccesos();
            vista.NavegarAsistenciaClase += (s, e) => MostrarAsistenciaPorClase();
            ContentArea.Content = vista;
        }

        private void MostrarConfiguracion()
        {
            ContentArea.Content = new ParametrosGeneralesPage();
        }


    }
}