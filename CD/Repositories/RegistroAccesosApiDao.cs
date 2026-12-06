using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class RegistroAccesosApiDao : IRegistroAccesoDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(RegistroAcceso registro)
        {
            var dto = MapearADto(registro);
            await _api.PostAsync<RegistroAccesosDto, object>("api/TblRegistroAccesos/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(RegistroAcceso registro)
        {
            var dto = MapearADto(registro);
            await _api.PutAsync<RegistroAccesosDto, object>("api/TblRegistroAccesos/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idRegistro)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblRegistroAccesos/Eliminar", new { lRegistro_Accesos_id = idRegistro });
            return eliminado ? 1 : 0;
        }

        public async Task<List<RegistroAcceso>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<RegistroAccesosDto>>("api/TblRegistroAccesos/ObtenerTodos");
            if (dtos == null) return new List<RegistroAcceso>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<RegistroAcceso?> ObtenerPorId(int idRegistro)
        {
            var dto = await _api.GetAsync<RegistroAccesosDto>($"api/TblRegistroAccesos/ObtenerPorId/{idRegistro}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static RegistroAcceso MapearAEntidad(RegistroAccesosDto dto)
        {
            return new RegistroAcceso(
                dto.lRegistro_Accesos_id,
                dto.lPersonas_id,
                dto.llector_id,
                dto.sRegistro_Autorizado,
                dto.sRegistro_motivo_denegacion,
                dto.sRegistro_fecha_hora
            );
        }

        private static RegistroAccesosDto MapearADto(RegistroAcceso entidad)
        {
            return new RegistroAccesosDto
            {
                lRegistro_Accesos_id = entidad.RegistroAccesoId,
                lPersonas_id = entidad.PersonaId,
                llector_id = entidad.LectorId,
                sRegistro_Autorizado = entidad.Autorizado,
                sRegistro_motivo_denegacion = entidad.MotivoDenegacion,
                sRegistro_fecha_hora = entidad.FechaHora
            };
        }
    }
}