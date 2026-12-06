using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class ContactoEmergenciaApiDao : IContactoEmergenciaDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(ContactoEmergencia contacto)
        {
            var dto = MapearADto(contacto);
            await _api.PostAsync<ContactoEmergenciaDto, object>("api/TblContactoEmergencia/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(ContactoEmergencia contacto)
        {
            var dto = MapearADto(contacto);
            await _api.PutAsync<ContactoEmergenciaDto, object>("api/TblContactoEmergencia/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idContacto)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblContactoEmergencia/Eliminar", new { lContacto_emerg_id = idContacto });
            return eliminado ? 1 : 0;
        }

        public async Task<List<ContactoEmergencia>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<ContactoEmergenciaDto>>("api/TblContactoEmergencia/ObtenerTodos");
            if (dtos == null) return new List<ContactoEmergencia>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<ContactoEmergencia?> ObtenerPorId(int idContacto)
        {
            var dto = await _api.GetAsync<ContactoEmergenciaDto>($"api/TblContactoEmergencia/ObtenerPorId/{idContacto}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static ContactoEmergencia MapearAEntidad(ContactoEmergenciaDto dto)
        {
            return new ContactoEmergencia(
                dto.lContacto_emerg_id,
                dto.lPersonas_id,
                dto.sContacto_emerg_nm,
                dto.sContacto_emerg_telefono,
                dto.sContacto_emerg_relacion,
                dto.sContacto_emerg_direccion
            );
        }

        private static ContactoEmergenciaDto MapearADto(ContactoEmergencia entidad)
        {
            return new ContactoEmergenciaDto
            {
                lContacto_emerg_id = entidad.ContactoEmergenciaId,
                lPersonas_id = entidad.PersonaId,
                sContacto_emerg_nm = entidad.Nombre,
                sContacto_emerg_telefono = entidad.Telefono,
                sContacto_emerg_relacion = entidad.Relacion,
                sContacto_emerg_direccion = entidad.Direccion
            };
        }
    }
}