using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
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

        private void DgLectores_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (sender is DependencyObject dep)
            {
                var scrollInterno = FindVisualChild<ScrollViewer>(dep);
                if (scrollInterno != null && scrollInterno.ScrollableHeight > 0)
                {
                    scrollInterno.ScrollToVerticalOffset(scrollInterno.VerticalOffset - e.Delta);
                    e.Handled = true;
                    return;
                }
            }

            DependencyObject parent = VisualTreeHelper.GetParent(this);
            while (parent != null && parent is not ScrollViewer)
                parent = VisualTreeHelper.GetParent(parent);

            if (parent is ScrollViewer parentScroll)
            {
                parentScroll.ScrollToVerticalOffset(parentScroll.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }

        private static T? FindVisualChild<T>(DependencyObject parent) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T typedChild) return typedChild;
                var result = FindVisualChild<T>(child);
                if (result != null) return result;
            }
            return null;
        }
    }
}