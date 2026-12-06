using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class DetalleHorarioApiDao : IDetalleHorarioDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(DetalleHorario detalle)
        {
            var dto = MapearADto(detalle);
            await _api.PostAsync<DetalleHorarioDto, object>("api/TblDetalleHorario/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(DetalleHorario detalle)
        {
            var dto = MapearADto(detalle);
            await _api.PutAsync<DetalleHorarioDto, object>("api/TblDetalleHorario/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idDetalleHorario)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblDetalleHorario/Eliminar", new { lDetalleHorario_id = idDetalleHorario });
            return eliminado ? 1 : 0;
        }

        public async Task<List<DetalleHorario>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<DetalleHorarioDto>>("api/TblDetalleHorario/ObtenerTodos");
            if (dtos == null) return new List<DetalleHorario>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<DetalleHorario?> ObtenerPorId(int idDetalleHorario)
        {
            var dto = await _api.GetAsync<DetalleHorarioDto>($"api/TblDetalleHorario/ObtenerPorId/{idDetalleHorario}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static DetalleHorario MapearAEntidad(DetalleHorarioDto dto)
        {
            return new DetalleHorario(
                dto.lDetalleHorario_id,
                dto.lhorario_id,
                dto.lGrupo_id,
                dto.sDetalleHorario_dia,
                dto.sDetalleHorario_hora_inicio,
                dto.sDetalleHorario_hora_fin
            );
        }

        private static DetalleHorarioDto MapearADto(DetalleHorario entidad)
        {
            return new DetalleHorarioDto
            {
                lDetalleHorario_id = entidad.DetalleHorarioId,
                lhorario_id = entidad.HorarioId,
                lGrupo_id = entidad.GrupoId,
                sDetalleHorario_dia = entidad.Dia,
                sDetalleHorario_hora_inicio = entidad.HoraInicio,
                sDetalleHorario_hora_fin = entidad.HoraFin
            };
        }
    }
}