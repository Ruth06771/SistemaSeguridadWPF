using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class ParametrosGeneralesPage : UserControl
    {
        public ParametrosGeneralesPage()
        {
            InitializeComponent();
            DataContext = new ConfiguracionSistemaViewModel(
                new ConfiguracionSistemaApiDao(),
                new UsuariosApiDao(),
                new PersonasApiDao());
        }
    }
}