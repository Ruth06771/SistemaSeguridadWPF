using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class TiposAccesoApiDao : ITiposAccesoDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(TiposAcceso tipoAcceso)
        {
            var dto = MapearADto(tipoAcceso);
            await _api.PostAsync<TiposAccesoDto, object>("api/TblTiposAcceso/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(TiposAcceso tipoAcceso)
        {
            var dto = MapearADto(tipoAcceso);
            await _api.PutAsync<TiposAccesoDto, object>("api/TblTiposAcceso/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idTipoRegistro)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblTiposAcceso/Eliminar", new { lTRegistro_id = idTipoRegistro });
            return eliminado ? 1 : 0;
        }

        public async Task<List<TiposAcceso>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<TiposAccesoDto>>("api/TblTiposAcceso/ObtenerTodos");
            if (dtos == null) return new List<TiposAcceso>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<TiposAcceso?> ObtenerPorId(int idTipoRegistro)
        {
            var dto = await _api.GetAsync<TiposAccesoDto>($"api/TblTiposAcceso/ObtenerPorId/{idTipoRegistro}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static TiposAcceso MapearAEntidad(TiposAccesoDto dto)
        {
            return new TiposAcceso(
                dto.lTRegistro_id,
                dto.sTRegistro_nombre,
                dto.sTRegistro_estado
            );
        }

        private static TiposAccesoDto MapearADto(TiposAcceso entidad)
        {
            return new TiposAccesoDto
            {
                lTRegistro_id = entidad.TipoRegistroId,
                sTRegistro_nombre = entidad.Nombre,
                sTRegistro_estado = entidad.Estado
            };
        }
    }
}