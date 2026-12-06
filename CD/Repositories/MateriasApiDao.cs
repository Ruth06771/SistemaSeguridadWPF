using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class MateriasApiDao : IMateriaDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Materia materia)
        {
            var dto = MapearADto(materia);
            await _api.PostAsync<MateriaDto, object>("api/TblMaterias/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Materia materia)
        {
            var dto = MapearADto(materia);
            await _api.PutAsync<MateriaDto, object>("api/TblMaterias/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idMateria)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblMaterias/Eliminar", new { lMateria_id = idMateria });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Materia>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<MateriaDto>>("api/TblMaterias/ObtenerTodos");
            if (dtos == null) return new List<Materia>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Materia?> ObtenerPorId(int idMateria)
        {
            var dto = await _api.GetAsync<MateriaDto>($"api/TblMaterias/ObtenerPorId/{idMateria}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Materia MapearAEntidad(MateriaDto dto)
        {
            return new Materia(
                dto.lMateria_id,
                dto.sMateria_codigo,
                dto.sMateria_nombre,
                dto.sMateria_estado
            );
        }

        private static MateriaDto MapearADto(Materia entidad)
        {
            return new MateriaDto
            {
                lMateria_id = entidad.MateriaId,
                sMateria_codigo = entidad.Codigo,
                sMateria_nombre = entidad.Nombre,
                sMateria_estado = entidad.Estado
            };
        }
    }
}