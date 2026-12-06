using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class LectoresApiDao : ILectoresDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Lector lector)
        {
            var dto = MapearADto(lector);
            await _api.PostAsync<LectoresDto, object>("api/TblLectores/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Lector lector)
        {
            var dto = MapearADto(lector);
            await _api.PutAsync<LectoresDto, object>("api/TblLectores/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idLector)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblLectores/Eliminar", new { lLector_id = idLector });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Lector>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<LectoresDto>>("api/TblLectores/ObtenerTodos");
            if (dtos == null) return new List<Lector>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Lector?> ObtenerPorId(int idLector)
        {
            var dto = await _api.GetAsync<LectoresDto>($"api/TblLectores/ObtenerPorId/{idLector}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Lector MapearAEntidad(LectoresDto dto)
        {
            return new Lector(
                dto.lLector_id,
                dto.lArea_id,
                dto.sLector_codigo,
                dto.sLector_ip,
                dto.sLector_mac,
                dto.sLector_tipo_acceso,
                dto.sLector_estado,
                dto.sLector_ultimo_ping
            );
        }

        private static LectoresDto MapearADto(Lector entidad)
        {
            return new LectoresDto
            {
                lLector_id = entidad.LectorId,
                lArea_id = entidad.AreaId,
                sLector_codigo = entidad.Codigo,
                sLector_ip = entidad.Ip,
                sLector_mac = entidad.Mac,
                sLector_tipo_acceso = entidad.TipoAcceso,
                sLector_estado = entidad.Estado,
                sLector_ultimo_ping = entidad.UltimoPing
            };
        }
    }
}