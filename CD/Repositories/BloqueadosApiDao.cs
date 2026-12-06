using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class BloqueadosApiDao : IBloqueadosDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Bloqueados bloqueado)
        {
            var dto = MapearADto(bloqueado);
            await _api.PostAsync<BloqueadosDto, object>("api/TblBloqueados/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Bloqueados bloqueado)
        {
            var dto = MapearADto(bloqueado);
            await _api.PutAsync<BloqueadosDto, object>("api/TblBloqueados/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idBloqueados)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblBloqueados/Eliminar", new { lBloqueados_id = idBloqueados });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Bloqueados>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<BloqueadosDto>>("api/TblBloqueados/ObtenerTodos");
            if (dtos == null) return new List<Bloqueados>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Bloqueados?> ObtenerPorId(int idBloqueados)
        {
            var dto = await _api.GetAsync<BloqueadosDto>($"api/TblBloqueados/ObtenerPorId/{idBloqueados}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Bloqueados MapearAEntidad(BloqueadosDto dto)
        {
            return new Bloqueados(
                dto.lBloqueados_id,
                dto.lPersonas_id,
                dto.sBloqueado_fecha_inicio,
                dto.sBloqueado_estado,
                dto.sBloqueado_motivo,
                dto.sBloqueado_fecha_fin
            );
        }

        private static BloqueadosDto MapearADto(Bloqueados entidad)
        {
            return new BloqueadosDto
            {
                lBloqueados_id = entidad.BloqueadoId,
                lPersonas_id = entidad.PersonaId,
                sBloqueado_fecha_inicio = entidad.FechaInicio,
                sBloqueado_estado = entidad.Estado,
                sBloqueado_motivo = entidad.Motivo,
                sBloqueado_fecha_fin = entidad.FechaFin
            };
        }
    }
}