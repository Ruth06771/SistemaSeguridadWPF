using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views
{
    public partial class PersonasPage : UserControl
    {
        public PersonasPage()
        {
            InitializeComponent();
            DataContext = new PersonasViewModel(
                new PersonasApiDao(),
                new ContactoEmergenciaApiDao(),
                new TiposAccesoApiDao(),
                new AccesoPersonaDao()
            );
        }
    }
}