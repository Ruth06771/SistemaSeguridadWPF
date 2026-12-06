using CD.Repositories;
using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Wpf.Ui.Controls;
using MessageBox = System.Windows.MessageBox;
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxImage = System.Windows.MessageBoxImage;

namespace SistemaDeSeguridadWPF.Views.Windows
{
    public partial class LoginWindow : Window
    {
        private readonly AuthApiDao _authDao = new();
        private bool _passwordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
            Loaded += (_, _) => EmailTextBox.Focus();
        }

        private async void Ingresar_Click(object sender, RoutedEventArgs e)
        {
            await EjecutarLoginAsync();
        }

        private async void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                await EjecutarLoginAsync();
            }
        }

        private async Task EjecutarLoginAsync()
        {
            string correo = EmailTextBox.Text?.Trim() ?? string.Empty;
            string password = _passwordVisible
                ? VisiblePasswordTextBox.Text
                : PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(correo))
            {
                MessageBox.Show("Por favor, ingrese su correo institucional.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                EmailTextBox.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Por favor, ingrese su contraseña.",
                    "Validación", MessageBoxButton.OK, MessageBoxImage.Warning);
                if (_passwordVisible) VisiblePasswordTextBox.Focus();
                else PasswordBox.Focus();
                return;
            }

            try
            {
                IngresarButton.IsEnabled = false;
                IngresarButtonText.Text = "VALIDANDO...";

                await _authDao.IniciarSesionAsync(correo, password);

                MainWindow ventanaPrincipal = new MainWindow();
                Application.Current.MainWindow = ventanaPrincipal;
                ventanaPrincipal.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,
                    "Acceso Denegado", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                IngresarButton.IsEnabled = true;
                IngresarButtonText.Text = "INGRESAR";
            }
        }

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            _passwordVisible = !_passwordVisible;

            if (_passwordVisible)
            {
                VisiblePasswordTextBox.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                VisiblePasswordTextBox.Visibility = Visibility.Visible;
                EyeIcon.Symbol = SymbolRegular.EyeOff24;
                VisiblePasswordTextBox.Focus();
                VisiblePasswordTextBox.CaretIndex = VisiblePasswordTextBox.Text.Length;
            }
            else
            {
                PasswordBox.Password = VisiblePasswordTextBox.Text;
                VisiblePasswordTextBox.Visibility = Visibility.Collapsed;
                PasswordBox.Visibility = Visibility.Visible;
                EyeIcon.Symbol = SymbolRegular.Eye24;
                PasswordBox.Focus();
            }
        }

        private void OlvidasteContrasena_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Por motivos de seguridad institucional, solicite el restablecimiento de su contraseña al Administrador de Sistemas.",
                "Recuperación de Acceso",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}