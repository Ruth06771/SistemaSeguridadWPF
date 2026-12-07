using SistemaDeSeguridadWPF.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class DashboardPage : UserControl
    {
        private readonly DashboardViewModel _viewModel;

        public DashboardPage()
        {
            InitializeComponent();
            _viewModel = new DashboardViewModel();
            DataContext = _viewModel;

            Loaded += DashboardPage_Loaded;
        }

        private async void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (!ReferenceEquals(DataContext, _viewModel))
                DataContext = _viewModel;

            await _viewModel.CargarDatosAsync();
        }

        // =========================================================
        // CLICS EN TARJETAS KPI
        // =========================================================
        private void KpiPersonas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Personas" },
                nombresPaginas: new[] { "PersonasPage", "PersonaPage" });

        private void KpiGrupos_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Usuarios y Roles", "Grupos" },
                nombresPaginas: new[] { "GruposPage" });

        private void KpiAccesos_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Reportes" },
                nombresPaginas: new[] { "HistorialAccesosPage", "ReportesPage" });

        private void KpiInfraestructura_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Infraestructura" },
                nombresPaginas: new[] { "LaboratoriosAulasPage", "InfraestructuraPage", "AreasPage" });

        // =========================================================
        // CLICS EN ACCESOS DIRECTOS Y ÚLTIMOS INTENTOS DENEGADOS
        // =========================================================
        private void BtnIrPersonas_Click(object sender, RoutedEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Personas" },
                nombresPaginas: new[] { "PersonasPage", "PersonaPage" });

        private void BtnIrGrupos_Click(object sender, RoutedEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Usuarios y Roles", "Grupos" },
                nombresPaginas: new[] { "GruposPage" });

        private void BtnIrReportes_Click(object sender, RoutedEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Reportes" },
                nombresPaginas: new[] { "HistorialAccesosPage", "ReportesPage" });

        private void BtnIrSeguridadDenegados_Click(object sender, RoutedEventArgs e)
            => RedirigirAModulo(
                palabrasBotonMenu: new[] { "Seguridad", "Reportes" },
                nombresPaginas: new[]
                {
                    "AlertasMonitoreoPage",
                    "UsuariosBloqueadosPage",
                    "SeguridadPage",
                    "HistorialAccesosPage"
                });

        // =========================================================
        // MOTOR DE REDIRECCIÓN ENTRE MÓDULOS Y MENÚ SUPERIOR
        // =========================================================
        private void RedirigirAModulo(string[] palabrasBotonMenu, string[] nombresPaginas)
        {
            var ventanaPrincipal = Window.GetWindow(this);

            // 1. Intentar activar el botón correspondiente en la barra de navegación superior de MainWindow
            if (ventanaPrincipal != null)
            {
                var botonesMenu = EncontrarHijosVisuales<ButtonBase>(ventanaPrincipal);
                foreach (var palabra in palabrasBotonMenu)
                {
                    var btnMenu = botonesMenu.FirstOrDefault(b =>
                    {
                        string texto = ExtraerTextoControl(b);
                        return !string.IsNullOrWhiteSpace(texto) &&
                               texto.Contains(palabra, StringComparison.OrdinalIgnoreCase);
                    });

                    if (btnMenu != null)
                    {
                        if (btnMenu is ToggleButton tb)
                            tb.IsChecked = true;

                        if (btnMenu.Command != null && btnMenu.Command.CanExecute(btnMenu.CommandParameter))
                        {
                            btnMenu.Command.Execute(btnMenu.CommandParameter);
                            return;
                        }

                        btnMenu.RaiseEvent(new RoutedEventArgs(ButtonBase.ClickEvent));
                        return;
                    }
                }
            }

            // 2. Respaldo: instanciar directamente la UserControl / Page y cargarla en el contenedor principal
            var asm = typeof(DashboardPage).Assembly;
            foreach (var nombre in nombresPaginas)
            {
                var tipo = asm.GetTypes().FirstOrDefault(t =>
                    t.Name.Equals(nombre, StringComparison.OrdinalIgnoreCase) &&
                    typeof(UserControl).IsAssignableFrom(t));

                if (tipo != null && Activator.CreateInstance(tipo) is UserControl paginaDestino)
                {
                    NavegarDirectoEnContenedor(paginaDestino);
                    return;
                }
            }
        }

        private void NavegarDirectoEnContenedor(UserControl destino)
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

        private static IEnumerable<T> EncontrarHijosVisuales<T>(DependencyObject padre) where T : DependencyObject
        {
            int count = VisualTreeHelper.GetChildrenCount(padre);
            for (int i = 0; i < count; i++)
            {
                var hijo = VisualTreeHelper.GetChild(padre, i);
                if (hijo is T match)
                    yield return match;

                foreach (var nieto in EncontrarHijosVisuales<T>(hijo))
                    yield return nieto;
            }
        }

        private static string ExtraerTextoControl(DependencyObject obj)
        {
            if (obj is ContentControl cc && cc.Content is string s)
                return s;

            var textos = EncontrarHijosVisuales<TextBlock>(obj)
                .Select(tb => tb.Text)
                .Where(t => !string.IsNullOrWhiteSpace(t));

            return string.Join(" ", textos);
        }
    }
}