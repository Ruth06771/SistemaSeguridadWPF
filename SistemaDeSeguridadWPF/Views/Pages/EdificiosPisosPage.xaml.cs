using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class EdificiosPisosPage : UserControl
    {
        public EdificiosPisosPage()
        {
            InitializeComponent();

            DataContext = new InfraestructuraViewModel(
                new EdificioApiDao(),
                new PisosApiDao(),
                new AreaApiDao());
        }

        private void DataGrid_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (MainScrollViewer != null)
            {
                MainScrollViewer.ScrollToVerticalOffset(MainScrollViewer.VerticalOffset - e.Delta);
                e.Handled = true;
            }
        }
    }


}