using System.Windows.Controls;
using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;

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
                new PisosApiDao()
            );
        }
    }
}