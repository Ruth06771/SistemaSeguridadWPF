using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class ReservasExtraordinariasPage : UserControl
    {
        public ReservasExtraordinariasPage()
        {
            InitializeComponent();
            DataContext = new PasesEspecialesViewModel(
                new PasesEspecialesApiDao(),
                new PersonasApiDao(),
                new LectoresApiDao(),
                new AreaApiDao());
        }
    }
}