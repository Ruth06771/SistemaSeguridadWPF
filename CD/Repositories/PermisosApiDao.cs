using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class PermisosApiDao : IPermisosDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Permiso permiso)
        {
            var dto = MapearADto(permiso);
            await _api.PostAsync<PermisosDto, object>("api/TblPermisos/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Permiso permiso)
        {
            var dto = MapearADto(permiso);
            await _api.PutAsync<PermisosDto, object>("api/TblPermisos/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idPermiso)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblPermisos/Eliminar", new { lPermisos_id = idPermiso });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Permiso>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<PermisosDto>>("api/TblPermisos/ObtenerTodos");
            if (dtos == null) return new List<Permiso>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Permiso?> ObtenerPorId(int idPermiso)
        {
            var dto = await _api.GetAsync<PermisosDto>($"api/TblPermisos/ObtenerPorId/{idPermiso}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Permiso MapearAEntidad(PermisosDto dto)
        {
            return new Permiso(
                dto.lPermisos_id,
                dto.lPerfiles_id,
                dto.lmodulo_id,
                dto.sPermisos_puede_ver,
                dto.sPermisos_puede_crear,
                dto.sPermisos_puede_editar,
                dto.sPermisos_puede_eliminar
            );
        }

        private static PermisosDto MapearADto(Permiso entidad)
        {
            return new PermisosDto
            {
                lPermisos_id = entidad.PermisoId,
                lPerfiles_id = entidad.PerfilId,
                lmodulo_id = entidad.ModuloId,
                sPermisos_puede_ver = entidad.PuedeVer,
                sPermisos_puede_crear = entidad.PuedeCrear,
                sPermisos_puede_editar = entidad.PuedeEditar,
                sPermisos_puede_eliminar = entidad.PuedeEliminar
            };
        }
    }
}