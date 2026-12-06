using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class AccesoPersonaDao : IAccesoPersonaDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(AccesoPersona accesoPersona)
        {
            var dto = MapearADto(accesoPersona);
            await _api.PostAsync<AccesoPersonaDto, object>("api/TblAccesoPersona/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(AccesoPersona accesoPersona)
        {
            var dto = MapearADto(accesoPersona);
            await _api.PutAsync<AccesoPersonaDto, object>("api/TblAccesoPersona/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idAcceso)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblAccesoPersona/Eliminar", new { lAcceso_id = idAcceso });
            return eliminado ? 1 : 0;
        }

        public async Task<List<AccesoPersona>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<AccesoPersonaDto>>("api/TblAccesoPersona/ObtenerTodos");
            if (dtos == null) return new List<AccesoPersona>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<AccesoPersona?> ObtenerPorId(int idAcceso)
        {
            var dto = await _api.GetAsync<AccesoPersonaDto>($"api/TblAccesoPersona/ObtenerPorId/{idAcceso}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static AccesoPersona MapearAEntidad(AccesoPersonaDto dto)
        {
            return new AccesoPersona(
                dto.lAcceso_id,
                dto.lTRegistro_id,
                dto.lPersonas_id
            );
        }

        private static AccesoPersonaDto MapearADto(AccesoPersona entidad)
        {
            return new AccesoPersonaDto
            {
                lAcceso_id = entidad.AccesoId,
                lTRegistro_id = entidad.RegistroId,
                lPersonas_id = entidad.PersonaId
            };
        }
    }
}