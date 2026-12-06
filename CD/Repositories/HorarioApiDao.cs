using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class HorarioApiDao : IHorarioDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Horario horario)
        {
            var dto = MapearADto(horario);
            await _api.PostAsync<HorarioDto, object>("api/TblHorario/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Horario horario)
        {
            var dto = MapearADto(horario);
            await _api.PutAsync<HorarioDto, object>("api/TblHorario/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idHorario)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblHorario/Eliminar", new { lhorario_id = idHorario });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Horario>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<HorarioDto>>("api/TblHorario/ObtenerTodos");
            if (dtos == null) return new List<Horario>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Horario?> ObtenerPorId(int idHorario)
        {
            var dto = await _api.GetAsync<HorarioDto>($"api/TblHorario/ObtenerPorId/{idHorario}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Horario MapearAEntidad(HorarioDto dto)
        {
            return new Horario(
                dto.lhorario_id,
                dto.lArea_id,
                dto.sHorario_fecha_inicio,
                dto.sHorario_fecha_fin
            );
        }

        private static HorarioDto MapearADto(Horario entidad)
        {
            return new HorarioDto
            {
                lhorario_id = entidad.HorarioId,
                lArea_id = entidad.AreaId,
                sHorario_fecha_inicio = entidad.FechaInicio,
                sHorario_fecha_fin = entidad.FechaFin
            };
        }
    }
}