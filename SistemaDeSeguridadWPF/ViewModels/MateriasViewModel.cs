using CN.Entidades;
using CN.Interfaces;
using SistemaDeSeguridadWPF.MVVM;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace SistemaDeSeguridadWPF.ViewModels
{
    public class MateriasViewModel : ViewModelBase
    {
        private readonly IMateriaDao _materiaDao;
        private List<Materia> _todasLasMaterias = new();
        private int _materiaIdEdicion = 0;

        public ObservableCollection<MateriaCatalogoItem> MateriasPaginadas { get; } = new();
        public ObservableCollection<PaginaItem> Paginas { get; } = new();

        public ObservableCollection<string> EstadosOpciones { get; } =
            new() { "Activo", "Inactivo" };

        // =========================================================
        // CAMPOS DEL FORMULARIO (dbo.TblMaterias)
        // =========================================================
        private string _codigoMateria = string.Empty;
        public string CodigoMateria
        {
            get => _codigoMateria;
            set => SetProperty(ref _codigoMateria, value);
        }

        private string _nombreMateria = string.Empty;
        public string NombreMateria
        {
            get => _nombreMateria;
            set => SetProperty(ref _nombreMateria, value);
        }

        private string _estadoSeleccionado = "Activo";
        public string EstadoSeleccionado
        {
            get => _estadoSeleccionado;
            set => SetProperty(ref _estadoSeleccionado, value);
        }

        public string TextoBotonGuardar => _materiaIdEdicion == 0 ? "Guardar Materia" : "Actualizar Materia";

        // =========================================================
        // BÚSQUEDA, SELECCIÓN Y PAGINACIÓN
        // =========================================================
        private MateriaCatalogoItem? _materiaSeleccionada;
        public MateriaCatalogoItem? MateriaSeleccionada
        {
            get => _materiaSeleccionada;
            set => SetProperty(ref _materiaSeleccionada, value);
        }

        private string _textoBusqueda = string.Empty;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                if (SetProperty(ref _textoBusqueda, value))
                {
                    _paginaActual = 1;
                    AplicarFiltroYPaginacion();
                }
            }
        }

        private int _paginaActual = 1;
        private int _totalPaginas = 1;
        public int FilasPorPagina { get; } = 6;

        private int _totalMaterias;
        public int TotalMaterias
        {
            get => _totalMaterias;
            set => SetProperty(ref _totalMaterias, value);
        }

        private string _rangoMostrado = "0-0";
        public string RangoMostrado
        {
            get => _rangoMostrado;
            set => SetProperty(ref _rangoMostrado, value);
        }

        private string _estadoServicio = "Conectando con servidor...";
        public string EstadoServicio
        {
            get => _estadoServicio;
            set => SetProperty(ref _estadoServicio, value);
        }

        // =========================================================
        // COMANDOS
        // =========================================================
        public ICommand GuardarMateriaCommand { get; }
        public ICommand CancelarCommand { get; }
        public ICommand EditarMateriaCommand { get; }
        public ICommand ToggleEstadoMateriaCommand { get; }
        public ICommand EliminarMateriaCommand { get; }
        public ICommand PaginaAnteriorCommand { get; }
        public ICommand PaginaSiguienteCommand { get; }
        public ICommand IrPaginaCommand { get; }

        public MateriasViewModel(IMateriaDao materiaDao)
        {
            _materiaDao = materiaDao ?? throw new ArgumentNullException(nameof(materiaDao));

            GuardarMateriaCommand = new AsyncRelayCommand(_ => GuardarMateriaAsync());
            CancelarCommand = new RelayCommand(_ => LimpiarFormulario());
            EditarMateriaCommand = new RelayCommand(p => CargarParaEdicion(p as MateriaCatalogoItem));
            ToggleEstadoMateriaCommand = new AsyncRelayCommand(p => AlternarEstadoAsync(p as MateriaCatalogoItem));
            EliminarMateriaCommand = new AsyncRelayCommand(p => EliminarMateriaAsync(p as MateriaCatalogoItem));

            PaginaAnteriorCommand = new RelayCommand(_ =>
            {
                if (_paginaActual > 1)
                {
                    _paginaActual--;
                    AplicarFiltroYPaginacion();
                }
            });

            PaginaSiguienteCommand = new RelayCommand(_ =>
            {
                if (_paginaActual < _totalPaginas)
                {
                    _paginaActual++;
                    AplicarFiltroYPaginacion();
                }
            });

            IrPaginaCommand = new RelayCommand(p =>
            {
                if (p != null && int.TryParse(p.ToString(), out int num) && num >= 1 && num <= _totalPaginas)
                {
                    _paginaActual = num;
                    AplicarFiltroYPaginacion();
                }
            });

            _ = CargarMateriasAsync();
        }

        // =========================================================
        // OPERACIONES CRUD
        // =========================================================
        public async Task CargarMateriasAsync()
        {
            try
            {
                EstadoServicio = "Sincronizando con dbo.TblMaterias...";
                var lista = await _materiaDao.ObtenerTodos();
                _todasLasMaterias = lista ?? new List<Materia>();
                AplicarFiltroYPaginacion();
                EstadoServicio = $"En línea / Sincronizado ({_todasLasMaterias.Count} materias)";
            }
            catch (Exception ex)
            {
                _todasLasMaterias = new List<Materia>();
                AplicarFiltroYPaginacion();
                EstadoServicio = $"Error API Materias: {ex.Message}";
            }
        }

        private void AplicarFiltroYPaginacion()
        {
            string q = TextoBusqueda?.Trim() ?? string.Empty;

            var filtradas = (string.IsNullOrEmpty(q)
                ? _todasLasMaterias
                : _todasLasMaterias.Where(m =>
                    m.Nombre.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.Codigo.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    m.MateriaId.ToString().Contains(q)))
                .OrderBy(m => m.MateriaId)
                .ToList();

            TotalMaterias = filtradas.Count;
            _totalPaginas = Math.Max(1, (int)Math.Ceiling((double)TotalMaterias / FilasPorPagina));
            if (_paginaActual > _totalPaginas) _paginaActual = _totalPaginas;

            var pagina = filtradas
                .Skip((_paginaActual - 1) * FilasPorPagina)
                .Take(FilasPorPagina)
                .ToList();

            MateriasPaginadas.Clear();
            foreach (var m in pagina)
            {
                MateriasPaginadas.Add(new MateriaCatalogoItem(m.MateriaId, m.Codigo, m.Nombre, m.Estado));
            }

            if (TotalMaterias == 0)
            {
                RangoMostrado = "0-0";
            }
            else
            {
                int inicio = ((_paginaActual - 1) * FilasPorPagina) + 1;
                int fin = Math.Min(_paginaActual * FilasPorPagina, TotalMaterias);
                RangoMostrado = $"{inicio}-{fin}";
            }

            Paginas.Clear();
            for (int i = 1; i <= _totalPaginas; i++)
            {
                Paginas.Add(new PaginaItem(i, i == _paginaActual));
            }
        }

        private async Task GuardarMateriaAsync()
        {
            try
            {
                if (string.IsNullOrWhiteSpace(CodigoMateria) || string.IsNullOrWhiteSpace(NombreMateria))
                {
                    EstadoServicio = "Complete el Código y el Nombre de la Materia.";
                    return;
                }

                bool activa = EstadoSeleccionado.Equals("Activo", StringComparison.OrdinalIgnoreCase);

                var entidad = new Materia(
                    _materiaIdEdicion,
                    CodigoMateria.Trim().ToUpper(),
                    NombreMateria.Trim(),
                    activa);

                if (_materiaIdEdicion == 0)
                    await _materiaDao.Crear(entidad);
                else
                    await _materiaDao.Actualizar(entidad);

                LimpiarFormulario();
                await CargarMateriasAsync();
                EstadoServicio = "Materia guardada correctamente en dbo.TblMaterias.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"Error al guardar materia: {ex.Message}";
            }
        }

        private void CargarParaEdicion(MateriaCatalogoItem? item)
        {
            if (item == null) return;
            _materiaIdEdicion = item.MateriaId;
            CodigoMateria = item.Codigo;
            NombreMateria = item.Nombre;
            EstadoSeleccionado = item.Estado ? "Activo" : "Inactivo";
            OnPropertyChanged(nameof(TextoBotonGuardar));
            EstadoServicio = $"Editando materia #{item.MateriaId} ({item.Codigo})...";
        }

        private async Task AlternarEstadoAsync(MateriaCatalogoItem? item)
        {
            if (item == null) return;
            try
            {
                var actualizada = new Materia(item.MateriaId, item.Codigo, item.Nombre, !item.Estado);
                await _materiaDao.Actualizar(actualizada);
                await CargarMateriasAsync();
                EstadoServicio = $"Estado de materia #{item.MateriaId} actualizado.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"Error al cambiar estado: {ex.Message}";
            }
        }

        private async Task EliminarMateriaAsync(MateriaCatalogoItem? item)
        {
            if (item == null) return;
            if (MessageBox.Show($"¿Eliminar la materia #{item.MateriaId} - '{item.Codigo} ({item.Nombre})'?",
                "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes)
                return;

            try
            {
                await _materiaDao.Eliminar(item.MateriaId);
                if (_materiaIdEdicion == item.MateriaId) LimpiarFormulario();
                await CargarMateriasAsync();
                EstadoServicio = $"Materia #{item.MateriaId} eliminada.";
            }
            catch (Exception ex)
            {
                EstadoServicio = $"No se pudo eliminar: {ex.Message}";
            }
        }

        private void LimpiarFormulario()
        {
            _materiaIdEdicion = 0;
            CodigoMateria = string.Empty;
            NombreMateria = string.Empty;
            EstadoSeleccionado = "Activo";
            MateriaSeleccionada = null;
            OnPropertyChanged(nameof(TextoBotonGuardar));
        }
    }

    public sealed record MateriaCatalogoItem(
        int MateriaId,
        string Codigo,
        string Nombre,
        bool Estado)
    {
        public string EstadoTexto => Estado ? "Activo" : "Inactivo";
    }

    public sealed record PaginaItem(int Numero, bool EsActual);
}