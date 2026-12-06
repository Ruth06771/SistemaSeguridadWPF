using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class PasesEspecialesApiDao : IPasesEspecialesDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(PasesEspeciales pase)
        {
            var dto = MapearADto(pase);
            await _api.PostAsync<PasesEspecialesDto, object>("api/TblPasesEspeciales/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(PasesEspeciales pase)
        {
            var dto = MapearADto(pase);
            await _api.PutAsync<PasesEspecialesDto, object>("api/TblPasesEspeciales/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idPase)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblPasesEspeciales/Eliminar", new { lPasesEspeciales_id = idPase });
            return eliminado ? 1 : 0;
        }

        public async Task<List<PasesEspeciales>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<PasesEspecialesDto>>("api/TblPasesEspeciales/ObtenerTodos");
            if (dtos == null) return new List<PasesEspeciales>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<PasesEspeciales?> ObtenerPorId(int idPase)
        {
            var dto = await _api.GetAsync<PasesEspecialesDto>($"api/TblPasesEspeciales/ObtenerPorId/{idPase}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static PasesEspeciales MapearAEntidad(PasesEspecialesDto dto)
        {
            return new PasesEspeciales(
                dto.lPasesEspeciales_id,
                dto.lPersonas_id,
                dto.lLector_id,
                dto.lPasesEspeciales_motivo,
                dto.lPasesEspeciales_fecha_inicio,
                dto.lPasesEspeciales_fecha_fin,
                dto.lPasesEspeciales_estado
            );
        }

        private static PasesEspecialesDto MapearADto(PasesEspeciales entidad)
        {
            return new PasesEspecialesDto
            {
                lPasesEspeciales_id = entidad.PaseEspecialId,
                lPersonas_id = entidad.PersonaId,
                lLector_id = entidad.LectorId,
                lPasesEspeciales_motivo = entidad.Motivo,
                lPasesEspeciales_fecha_inicio = entidad.FechaInicio,
                lPasesEspeciales_fecha_fin = entidad.FechaFin,
                lPasesEspeciales_estado = entidad.Estado
            };
        }
    }
}