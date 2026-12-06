using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class UsuariosApiDao : IUsuariosDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Usuarios usuario)
        {
            var dto = MapearADto(usuario);
            await _api.PostAsync<UsuarioDto, object>("api/TblUsuarios/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Usuarios usuario)
        {
            var dto = MapearADto(usuario);
            await _api.PutAsync<UsuarioDto, object>("api/TblUsuarios/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idUsuarios)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblUsuarios/Eliminar", new { lUsuarios_id = idUsuarios });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Usuarios>> ObtenerTodos()
        {
            var listaDtos = await _api.GetAsync<List<UsuarioDto>>("api/TblUsuarios/ObtenerTodos");
            if (listaDtos == null) return new List<Usuarios>();

            return listaDtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Usuarios?> ObtenerPorId(int idUsuarios)
        {
            var dto = await _api.GetAsync<UsuarioDto>($"api/TblUsuarios/ObtenerPorId/{idUsuarios}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Usuarios MapearAEntidad(UsuarioDto dto)
        {
            return new Usuarios(
                dto.lUsuarios_id,
                dto.lPersonas_id,
                dto.lPerfiles_id,
                dto.sUsuario_correo,
                dto.sUsuario_password,
                dto.sUsuario_estado
            );
        }

        private static UsuarioDto MapearADto(Usuarios entidad)
        {
            return new UsuarioDto
            {
                lUsuarios_id = entidad.UsuarioId,
                lPersonas_id = entidad.PersonaId,
                lPerfiles_id = entidad.PerfilId,
                sUsuario_correo = entidad.Correo,
                sUsuario_password = entidad.Password,
                sUsuario_estado = entidad.Estado
            };
        }
    }
}