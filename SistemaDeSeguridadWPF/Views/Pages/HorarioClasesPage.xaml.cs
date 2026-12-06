using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class HorariosClasesPage : UserControl
    {
        public HorariosClasesPage()
        {
            InitializeComponent();
            DataContext = new HorariosViewModel(
                new HorarioApiDao(),
                new DetalleHorarioApiDao(),
                new AreaApiDao(),
                new GrupoApiDao(),
                new AcademicoApiDao(),
                new MateriasApiDao());
        }
    }
}