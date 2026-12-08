using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SistemaDeSeguridadWPF.Views.Components
{
    /// <summary>
    /// Lógica de interacción para Header.xaml
    /// </summary>
    public partial class Header : UserControl
    {
        public Header()
        {
            InitializeComponent();
        }

        private void BtnSalir_Click(object sender, RoutedEventArgs e)
        {
            var confirmar = MessageBox.Show(
                "¿Está seguro que desea cerrar la sesión actual?",
                "Cerrar Sesión - UEB Security",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmar != MessageBoxResult.Yes)
                return;

            LimpiarSesionActual();

            Window? ventanaActual = Window.GetWindow(this);

            // Busca automáticamente tu ventana de Login (ej. LoginWindow)
            var tipoLogin = typeof(Header).Assembly
                .GetTypes()
                .FirstOrDefault(t =>
                    typeof(Window).IsAssignableFrom(t) &&
                    t != ventanaActual?.GetType() &&
                    (t.Name.Contains("Login", StringComparison.OrdinalIgnoreCase) ||
                     t.Name.Contains("InicioSesion", StringComparison.OrdinalIgnoreCase)));

            if (tipoLogin != null && Activator.CreateInstance(tipoLogin) is Window ventanaLogin)
            {
                Application.Current.MainWindow = ventanaLogin;
                ventanaLogin.Show();
                ventanaActual?.Close();
            }
            else
            {
                MessageBox.Show(
                    "No se encontró la ventana de inicio de sesión.",
                    "Aviso",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private static void LimpiarSesionActual()
        {
            var asm = typeof(Header).Assembly;
            var claseSesion = asm.GetTypes().FirstOrDefault(t =>
                t.Name.Equals("SesionActual", StringComparison.OrdinalIgnoreCase) ||
                t.Name.Equals("UserSession", StringComparison.OrdinalIgnoreCase) ||
                t.Name.Equals("SessionManager", StringComparison.OrdinalIgnoreCase));

            if (claseSesion == null) return;

            var metodoCerrar = claseSesion.GetMethod("CerrarSesion") ?? claseSesion.GetMethod("Clear");
            if (metodoCerrar != null && metodoCerrar.IsStatic)
            {
                metodoCerrar.Invoke(null, null);
                return;
            }

            foreach (var prop in claseSesion.GetProperties(BindingFlags.Public | BindingFlags.Static))
            {
                if (!prop.CanWrite) continue;
                if (!prop.PropertyType.IsValueType)
                    prop.SetValue(null, null);
                else if (prop.PropertyType == typeof(int))
                    prop.SetValue(null, 0);
            }
        }
    }
}