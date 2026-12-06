using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class ExternoApiDao : IExternoDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Externo externo)
        {
            var dto = MapearADto(externo);
            await _api.PostAsync<ExternoDto, object>("api/TblExterno/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Externo externo)
        {
            var dto = MapearADto(externo);
            await _api.PutAsync<ExternoDto, object>("api/TblExterno/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idGrupo)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblExterno/Eliminar", new { lGrupo_id = idGrupo });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Externo>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<ExternoDto>>("api/TblExterno/ObtenerTodos");
            if (dtos == null) return new List<Externo>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Externo?> ObtenerPorId(int idGrupo)
        {
            var dto = await _api.GetAsync<ExternoDto>($"api/TblExterno/ObtenerPorId/{idGrupo}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Externo MapearAEntidad(ExternoDto dto)
        {
            return new Externo(
                dto.lGrupo_id,
                dto.sExterno_nm
            );
        }

        private static ExternoDto MapearADto(Externo entidad)
        {
            return new ExternoDto
            {
                lGrupo_id = entidad.GrupoId,
                sExterno_nm = entidad.Nombre
            };
        }
    }
}