using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class PerfilesApiDao : IPerfilesDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Perfil perfil)
        {
            var dto = MapearADto(perfil);
            await _api.PostAsync<PerfilesDto, object>("api/TblPerfiles/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Perfil perfil)
        {
            var dto = MapearADto(perfil);
            await _api.PutAsync<PerfilesDto, object>("api/TblPerfiles/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idPerfil)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblPerfiles/Eliminar", new { lPerfiles_id = idPerfil });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Perfil>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<PerfilesDto>>("api/TblPerfiles/ObtenerTodos");
            if (dtos == null) return new List<Perfil>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Perfil?> ObtenerPorId(int idPerfil)
        {
            var dto = await _api.GetAsync<PerfilesDto>($"api/TblPerfiles/ObtenerPorId/{idPerfil}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Perfil MapearAEntidad(PerfilesDto dto)
        {
            return new Perfil(
                dto.lPerfiles_id,
                dto.sPerfiles_nm,
                dto.sPerfiles_estado,
                dto.sPerfiles_descripcion
            );
        }

        private static PerfilesDto MapearADto(Perfil entidad)
        {
            return new PerfilesDto
            {
                lPerfiles_id = entidad.PerfilId,
                sPerfiles_nm = entidad.Nombre,
                sPerfiles_estado = entidad.Estado,
                sPerfiles_descripcion = entidad.Descripcion
            };
        }
    }
}