using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class AreaApiDao : IAreaDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Area area)
        {
            var dto = MapearADto(area);
            await _api.PostAsync<AreaDto, object>("api/TblArea/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Area area)
        {
            var dto = MapearADto(area);
            await _api.PutAsync<AreaDto, object>("api/TblArea/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idArea)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblArea/Eliminar", new { lArea_id = idArea });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Area>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<AreaDto>>("api/TblArea/ObtenerTodos");
            if (dtos == null) return new List<Area>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Area?> ObtenerPorId(int idArea)
        {
            var dto = await _api.GetAsync<AreaDto>($"api/TblArea/ObtenerPorId/{idArea}");
            return dto == null ? null : MapearAEntidad(dto);
        }


        private static Area MapearAEntidad(AreaDto dto)
        {
            // Recuperamos los registros de la API,
            // incluso aquellos cuya capacidad sea cero.
            return new Area(
                dto.lArea_id,
                dto.lPisos_id,
                dto.sArea_nombre,
                dto.sArea_capacidad_maxima,
                dto.sArea_estado,
                dto.sArea_codigo_aula,
                permitirCapacidadCero: true
            );
        }


        private static AreaDto MapearADto(Area entidad)
        {
            return new AreaDto
            {
                lArea_id = entidad.AreaId,
                lPisos_id = entidad.PisoId,
                sArea_nombre = entidad.Nombre,
                sArea_capacidad_maxima = entidad.CapacidadMaxima,
                sArea_estado = entidad.Estado,
                sArea_codigo_aula = entidad.CodigoAula
            };
        }
    }
}