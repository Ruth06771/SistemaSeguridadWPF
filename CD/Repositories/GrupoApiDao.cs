using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class GrupoApiDao : IGrupoDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Grupo grupo)
        {
            var dto = MapearADto(grupo);
            await _api.PostAsync<GrupoDto, object>("api/TblGrupo/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Grupo grupo)
        {
            var dto = MapearADto(grupo);
            await _api.PutAsync<GrupoDto, object>("api/TblGrupo/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idGrupo)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblGrupo/Eliminar", new { lGrupo_id = idGrupo });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Grupo>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<GrupoDto>>("api/TblGrupo/ObtenerTodos");
            if (dtos == null) return new List<Grupo>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Grupo?> ObtenerPorId(int idGrupo)
        {
            var dto = await _api.GetAsync<GrupoDto>($"api/TblGrupo/ObtenerPorId/{idGrupo}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Grupo MapearAEntidad(GrupoDto dto)
        {
            return new Grupo(
                dto.lGrupo_id,
                dto.sGrupo_descripcion,
                dto.sGrupo_estado,
                dto.sGrupo_tipo_grupo
            );
        }

        private static GrupoDto MapearADto(Grupo entidad)
        {
            return new GrupoDto
            {
                lGrupo_id = entidad.GrupoId,
                sGrupo_descripcion = entidad.Descripcion,
                sGrupo_estado = entidad.Estado,
                sGrupo_tipo_grupo = entidad.TipoGrupo
            };
        }
    }
}