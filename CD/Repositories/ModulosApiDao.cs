using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class ModulosApiDao : IModulosDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Modulo modulo)
        {
            var dto = MapearADto(modulo);
            await _api.PostAsync<ModulosDto, object>("api/TblModulos/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Modulo modulo)
        {
            var dto = MapearADto(modulo);
            await _api.PutAsync<ModulosDto, object>("api/TblModulos/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idModulo)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblModulos/Eliminar", new { lModulo_id = idModulo });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Modulo>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<ModulosDto>>("api/TblModulos/ObtenerTodos");
            if (dtos == null) return new List<Modulo>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Modulo?> ObtenerPorId(int idModulo)
        {
            var dto = await _api.GetAsync<ModulosDto>($"api/TblModulos/ObtenerPorId/{idModulo}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Modulo MapearAEntidad(ModulosDto dto)
        {
            return new Modulo(
                dto.lModulo_id,
                dto.sModulo_nm,
                dto.sModulo_estado
            );
        }

        private static ModulosDto MapearADto(Modulo entidad)
        {
            return new ModulosDto
            {
                lModulo_id = entidad.ModuloId,
                sModulo_nm = entidad.Nombre,
                sModulo_estado = entidad.Estado
            };
        }
    }
}