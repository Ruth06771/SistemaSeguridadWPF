using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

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
    }
}