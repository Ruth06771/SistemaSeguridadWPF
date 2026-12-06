using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class LogsSistemasApiDao : ILogsSistemasDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(LogSistemas log)
        {
            var dto = MapearADto(log);
            await _api.PostAsync<LogsSistemaDto, object>("api/TblLogsSistemas/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(LogSistemas log)
        {
            var dto = MapearADto(log);
            await _api.PutAsync<LogsSistemaDto, object>("api/TblLogsSistemas/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idLog)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblLogsSistemas/Eliminar", new { lLog_id = idLog });
            return eliminado ? 1 : 0;
        }

        public async Task<List<LogSistemas>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<LogsSistemaDto>>("api/TblLogsSistemas/ObtenerTodos");
            if (dtos == null) return new List<LogSistemas>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<LogSistemas?> ObtenerPorId(int idLog)
        {
            var dto = await _api.GetAsync<LogsSistemaDto>($"api/TblLogsSistemas/ObtenerPorId/{idLog}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static LogSistemas MapearAEntidad(LogsSistemaDto dto)
        {
            return new LogSistemas(
                dto.lLog_id,
                dto.lUsuarios_id,
                dto.sLog_modulo,
                dto.sLog_accion,
                dto.sLog_detalle,
                dto.sLog_origen,
                dto.sLog_fecha_origen
            );
        }

        private static LogsSistemaDto MapearADto(LogSistemas entidad)
        {
            return new LogsSistemaDto
            {
                lLog_id = entidad.LogId,
                lUsuarios_id = entidad.UsuarioId,
                sLog_modulo = entidad.Modulo,
                sLog_accion = entidad.Accion,
                sLog_detalle = entidad.Detalle,
                sLog_origen = entidad.Origen,
                sLog_fecha_origen = entidad.FechaOrigen
            };
        }
    }
}