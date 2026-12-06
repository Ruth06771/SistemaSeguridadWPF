using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class LaboratoriosAulasPage : UserControl
    {
        public LaboratoriosAulasPage()
        {
            InitializeComponent();

            DataContext = new LaboratoriosAulasViewModel(
                new AreaApiDao(),
                new EdificioApiDao(),
                new PisosApiDao());
        }

        private void DgAreas_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            // 1. Si la tabla tiene filas suficientes para deslizarse internamente, mueve su scroll oculto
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

            // 2. Si no hay scroll interno, delega el evento al ScrollViewer padre de la ventana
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