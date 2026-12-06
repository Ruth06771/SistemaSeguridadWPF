using System.Windows;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Components
{
    public partial class NavigationBar : UserControl
    {
        // Eventos de navegación
        public event RoutedEventHandler? InicioClick;
        public event RoutedEventHandler? PersonasClick;
        public event RoutedEventHandler? InfraestructuraClick;
        public event RoutedEventHandler? HorariosClick;
        public event RoutedEventHandler? UsuariosRolesClick;
        public event RoutedEventHandler? SeguridadClick;
        public event RoutedEventHandler? ReportesClick;
        public event RoutedEventHandler? ConfiguracionClick;

        public NavigationBar()
        {
            InitializeComponent();

            // Página inicial seleccionada
            SetActiveButton(BtnInicio);
        }

        // Cambiar visualmente el botón seleccionado
        private void SetActiveButton(Button selectedButton)
        {
            Button[] buttons =
            {
                BtnInicio,
                BtnPersonas,
                BtnInfraestructura,
                BtnHorarios,
                BtnUsuariosRoles,
                BtnSeguridad,
                BtnReportes,
                BtnConfiguracion
            };

            foreach (Button button in buttons)
            {
                button.Style =
                    (Style)FindResource("NavigationButton");
            }

            selectedButton.Style =
                (Style)FindResource("NavigationButtonActive");
        }

        // Permite cambiar la selección desde MainWindow
        public void SetActivePage(string page)
        {
            switch (page)
            {
                case "Inicio":
                    SetActiveButton(BtnInicio);
                    break;

                case "Personas":
                    SetActiveButton(BtnPersonas);
                    break;

                case "Infraestructura":
                    SetActiveButton(BtnInfraestructura);
                    break;

                case "Horarios":
                    SetActiveButton(BtnHorarios);
                    break;

                case "Usuarios y Roles":
                    SetActiveButton(BtnUsuariosRoles);
                    break;

                case "Seguridad":
                    SetActiveButton(BtnSeguridad);
                    break;

                case "Reportes":
                    SetActiveButton(BtnReportes);
                    break;

                case "Configuración":
                    SetActiveButton(BtnConfiguracion);
                    break;
            }
        }

        // NAVEGACIÓN INICIO
        private void BtnInicio_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnInicio);
            InicioClick?.Invoke(this, e);
        }

        // NAVEGACIÓN PERSONAS
        private void BtnPersonas_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnPersonas);
            PersonasClick?.Invoke(this, e);
        }

        // NAVEGACIÓN INFRAESTRUCTURA
        private void BtnInfraestructura_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnInfraestructura);
            InfraestructuraClick?.Invoke(this, e);
        }

        // NAVEGACIÓN HORARIOS
        private void BtnHorarios_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnHorarios);
            HorariosClick?.Invoke(this, e);
        }

        // NAVEGACIÓN USUARIOS Y ROLES
        private void BtnUsuariosRoles_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnUsuariosRoles);
            UsuariosRolesClick?.Invoke(this, e);
        }

        // NAVEGACIÓN SEGURIDAD
        private void BtnSeguridad_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnSeguridad);
            SeguridadClick?.Invoke(this, e);
        }

        // NAVEGACIÓN REPORTES
        private void BtnReportes_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnReportes);
            ReportesClick?.Invoke(this, e);
        }

        // NAVEGACIÓN CONFIGURACIÓN
        private void BtnConfiguracion_Click(object sender, RoutedEventArgs e)
        {
            SetActiveButton(BtnConfiguracion);
            ConfiguracionClick?.Invoke(this, e);
        }
    }
}