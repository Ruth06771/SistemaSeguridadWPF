using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class MateriasAsignaturasPage : UserControl
    {
        public MateriasAsignaturasPage()
        {
            InitializeComponent();
            DataContext = new MateriasViewModel(new MateriasApiDao());
        }
    }
}