
using CD.Repositories;
using SistemaDeSeguridadWPF.ViewModels;
using System.Windows.Controls;

namespace SistemaDeSeguridadWPF.Views.Pages
{
    public partial class PerfilesRolesPage : UserControl
    {
        public PerfilesRolesPage()
        {
            InitializeComponent();

            // =================================================
            // CONEXIÓN CON LOS DAO DEL PROYECTO
            // =================================================
            // Estos DAO ya existen en la carpeta CD/Repositories.
            // Cada uno consulta su respectivo controlador del backend.

            var perfilesDao = new PerfilesApiDao();
            var permisosDao = new PermisosApiDao();
            var modulosDao = new ModulosApiDao();

            // =================================================
            // ASIGNAR EL VIEWMODEL A LA VISTA
            // =================================================
            // Esto permite que los Binding del XAML encuentren
            // las propiedades, colecciones y comandos.

            DataContext = new PerfilesRolesViewModel(
                perfilesDao,
                permisosDao,
                modulosDao
            );
        }
    }
}
