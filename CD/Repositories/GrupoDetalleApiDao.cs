using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class GrupoDetalleApiDao : IGrupoDetalleDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(GrupoDetalle detalle)
        {
            var dto = MapearADto(detalle);
            await _api.PostAsync<GrupoDetalleDto, object>("api/TblGrupoDetalle/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(GrupoDetalle detalle)
        {
            var dto = MapearADto(detalle);
            await _api.PutAsync<GrupoDetalleDto, object>("api/TblGrupoDetalle/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idGrupoDetalle)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblGrupoDetalle/Eliminar", new { lGrupoDetalle_id = idGrupoDetalle });
            return eliminado ? 1 : 0;
        }

        public async Task<List<GrupoDetalle>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<GrupoDetalleDto>>("api/TblGrupoDetalle/ObtenerTodos");
            if (dtos == null) return new List<GrupoDetalle>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<GrupoDetalle?> ObtenerPorId(int idGrupoDetalle)
        {
            var dto = await _api.GetAsync<GrupoDetalleDto>($"api/TblGrupoDetalle/ObtenerPorId/{idGrupoDetalle}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static GrupoDetalle MapearAEntidad(GrupoDetalleDto dto)
        {
            return new GrupoDetalle(
                dto.lGrupoDetalle_id,
                dto.lPersonas_id,
                dto.lGrupo_id,
                dto.sGrupoDetalle_fecha,
                dto.sGrupoDetalle_tipo,
                dto.sGrupoDetalle_estado
            );
        }

        private static GrupoDetalleDto MapearADto(GrupoDetalle entidad)
        {
            return new GrupoDetalleDto
            {
                lGrupoDetalle_id = entidad.GrupoDetalleId,
                lPersonas_id = entidad.PersonaId,
                lGrupo_id = entidad.GrupoId,
                sGrupoDetalle_fecha = entidad.Fecha,
                sGrupoDetalle_tipo = entidad.Tipo,
                sGrupoDetalle_estado = entidad.Estado
            };
        }
    }
}