using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class UsuariosRolesPage : UserControl
    {
        public UsuariosRolesPage()
        {
            InitializeComponent();
            MostrarCuentasUsuario();
        }

        // CUENTAS DE USUARIO
        private void MostrarCuentasUsuario()
        {
            SubPageContent.Content = new CuentasUsuarioPage();
            ActivarBoton(BtnCuentasUsuario);
        }

        // PERFILES Y ROLES
        private void MostrarPerfilesRoles()
        {
            SubPageContent.Content = new PerfilesRolesPage();
            ActivarBoton(BtnPerfilesRoles);
        }

        // ESTADO VISUAL DE LA SUBPESTAÑA ACTIVA
        private void ActivarBoton(Button seleccionado)
        {
            Button[] botones =
            {
                BtnCuentasUsuario,
                BtnPerfilesRoles
            };

            foreach (Button boton in botones)
            {
                boton.Foreground =
                    (Brush)FindResource("SecondaryTextBrush");
                boton.BorderBrush = Brushes.Transparent;
            }

            seleccionado.Foreground =
                (Brush)FindResource("AccentBrush");
            seleccionado.BorderBrush =
                (Brush)FindResource("AccentBrush");
        }

        // EVENTOS
        private void BtnCuentasUsuario_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarCuentasUsuario();
        }

        private void BtnPerfilesRoles_Click(
            object sender, RoutedEventArgs e)
        {
            MostrarPerfilesRoles();
        }
    }
}
