using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class DispositivosLectoresPage : UserControl
    {
        public DispositivosLectoresPage()
        {
            InitializeComponent();

            DataContext = new DispositivosLectoresViewModel(
                new LectoresApiDao(),
                new EdificioApiDao(),
                new PisosApiDao(),
                new AreaApiDao());
        }
    }
}