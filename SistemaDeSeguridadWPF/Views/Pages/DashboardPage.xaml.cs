
using System.Windows.Controls;
using SistemaDeSeguridadWPF.ViewModels;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class DashboardPage : UserControl
    {
        public DashboardPage()
        {
            InitializeComponent();

            DataContext = new DashboardViewModel();
        }
    }
}
