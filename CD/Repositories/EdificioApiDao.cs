using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class EdificioApiDao : IEdificioDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Edificio edificio)
        {
            var dto = MapearADto(edificio);
            await _api.PostAsync<EdificioDto, object>("api/TblEdificio/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Edificio edificio)
        {
            var dto = MapearADto(edificio);
            await _api.PutAsync<EdificioDto, object>("api/TblEdificio/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idEdificio)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblEdificio/Eliminar", new { lEdificio_id = idEdificio });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Edificio>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<EdificioDto>>("api/TblEdificio/ObtenerTodos");
            if (dtos == null) return new List<Edificio>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Edificio?> ObtenerPorId(int idEdificio)
        {
            var dto = await _api.GetAsync<EdificioDto>($"api/TblEdificio/ObtenerPorId/{idEdificio}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Edificio MapearAEntidad(EdificioDto dto)
        {
            return new Edificio(
                dto.lEdificio_id,
                dto.sEdificio_nombre,
                dto.sEdificio_estado,
                dto.sEdificio_descripcion
            );
        }

        private static EdificioDto MapearADto(Edificio entidad)
        {
            return new EdificioDto
            {
                lEdificio_id = entidad.EdificioId,
                sEdificio_nombre = entidad.Nombre,
                sEdificio_estado = entidad.Estado,
                sEdificio_descripcion = entidad.Descripcion
            };
        }
    }
}