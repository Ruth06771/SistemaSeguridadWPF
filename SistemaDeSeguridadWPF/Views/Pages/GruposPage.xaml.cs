using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class GruposPage : UserControl
    {
        public GruposPage()
        {
            InitializeComponent();
            DataContext = new GruposViewModel(
                new GrupoApiDao(),
                new GrupoDetalleApiDao(),
                new AcademicoApiDao(),
                new ExternoApiDao(),
                new MateriasApiDao(),
                new PersonasApiDao()
            );
        }
    }
}