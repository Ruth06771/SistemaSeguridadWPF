using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class PisosApiDao : IPisosDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Pisos piso)
        {
            var dto = MapearADto(piso);
            await _api.PostAsync<PisosDto, object>("api/TblPisos/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Pisos piso)
        {
            var dto = MapearADto(piso);
            await _api.PutAsync<PisosDto, object>("api/TblPisos/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idPiso)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblPisos/Eliminar", new { lPisos_id = idPiso });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Pisos>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<PisosDto>>("api/TblPisos/ObtenerTodos");
            if (dtos == null) return new List<Pisos>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Pisos?> ObtenerPorId(int idPiso)
        {
            var dto = await _api.GetAsync<PisosDto>($"api/TblPisos/ObtenerPorId/{idPiso}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Pisos MapearAEntidad(PisosDto dto)
        {
            return new Pisos(
                dto.lPisos_id,
                dto.lEdificio_id,
                dto.sPiso_nombre,
                dto.sPiso_codigo_corto
            );
        }

        private static PisosDto MapearADto(Pisos entidad)
        {
            return new PisosDto
            {
                lPisos_id = entidad.PisoId,
                lEdificio_id = entidad.EdificioId,
                sPiso_nombre = entidad.Nombre,
                sPiso_codigo_corto = entidad.CodigoCorto
            };
        }
    }
}