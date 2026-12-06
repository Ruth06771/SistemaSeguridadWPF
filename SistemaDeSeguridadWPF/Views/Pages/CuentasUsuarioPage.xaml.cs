using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class CuentasUsuarioPage : UserControl
    {
        public CuentasUsuarioPage()
        {
            InitializeComponent();

            DataContext = new UsuariosRolesViewModel(
                new UsuariosApiDao(),
                new PersonasApiDao(),
                new PerfilesApiDao()
                );
        }
    }
}
