using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class AcademicoApiDao : IAcademicoDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Academico academico)
        {
            var dto = MapearADto(academico);
            await _api.PostAsync<AcademicoDto, object>("api/TblAcademico/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Academico academico)
        {
            var dto = MapearADto(academico);
            await _api.PutAsync<AcademicoDto, object>("api/TblAcademico/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idGrupo)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblAcademico/Eliminar", new { lGrupo_id = idGrupo });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Academico>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<AcademicoDto>>("api/TblAcademico/ObtenerTodos");
            if (dtos == null) return new List<Academico>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Academico?> ObtenerPorId(int idGrupo)
        {
            var dto = await _api.GetAsync<AcademicoDto>($"api/TblAcademico/ObtenerPorId/{idGrupo}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Academico MapearAEntidad(AcademicoDto dto)
        {
            return new Academico(
                dto.lGrupo_id,
                dto.lMateria_id,
                dto.sAcademico_nombre_grupo
            );
        }

        private static AcademicoDto MapearADto(Academico entidad)
        {
            return new AcademicoDto
            {
                lGrupo_id = entidad.GrupoId,
                lMateria_id = entidad.MateriaId,
                sAcademico_nombre_grupo = entidad.NombreGrupo
            };
        }
    }
}