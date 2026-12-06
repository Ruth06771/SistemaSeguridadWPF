using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class PersonasApiDao : IPersonasDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(Persona persona)
        {
            var dto = MapearADto(persona);
            await _api.PostAsync<PersonaDto, object>("api/TblPersonas/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(Persona persona)
        {
            var dto = MapearADto(persona);
            await _api.PutAsync<PersonaDto, object>("api/TblPersonas/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idPersonas)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblPersonas/Eliminar", new { lPersonas_id = idPersonas });
            return eliminado ? 1 : 0;
        }

        public async Task<List<Persona>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<PersonaDto>>("api/TblPersonas/ObtenerTodos");
            if (dtos == null) return new List<Persona>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<Persona?> ObtenerPorId(int idPersonas)
        {
            var dto = await _api.GetAsync<PersonaDto>($"api/TblPersonas/ObtenerPorId/{idPersonas}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static Persona MapearAEntidad(PersonaDto dto)
        {
            return new Persona(
                dto.lPersonas_id,
                dto.sPersonas_nm,
                dto.sPersonas_aps,
                dto.sPersonas_fecha_nacimiento,
                dto.sPersonas_correo,
                dto.sPersonas_telefono,
                dto.sPersonas_numero_carnet,
                dto.sPersonas_sexo,
                dto.sPersonas_tipo_sangre,
                dto.sPersonas_estado,
                dto.sPersonas_fecha_registro,
                dto.sPersonas_direccion,
                dto.sPersonas_tipo_persona,
                dto.sTarjetas_uid,
                dto.sTarjetas_pin,
                dto.sTarjetas_estado
            );
        }

        private static PersonaDto MapearADto(Persona entidad)
        {
            return new PersonaDto
            {
                lPersonas_id = entidad.PersonaId,
                sPersonas_nm = entidad.Nombre,
                sPersonas_aps = entidad.Apellidos,
                sPersonas_fecha_nacimiento = entidad.FechaNacimiento,
                sPersonas_correo = entidad.Correo,
                sPersonas_telefono = entidad.Telefono,
                sPersonas_numero_carnet = entidad.NumeroCarnet,
                sPersonas_sexo = entidad.Sexo,
                sPersonas_tipo_sangre = entidad.TipoSangre,
                sPersonas_estado = entidad.Estado,
                sPersonas_fecha_registro = entidad.FechaRegistro,
                sPersonas_direccion = entidad.Direccion,
                sPersonas_tipo_persona = entidad.TipoPersona,
                sTarjetas_uid = entidad.TarjetaUid,
                sTarjetas_pin = entidad.TarjetaPin,
                sTarjetas_estado = entidad.TarjetaEstado
            };
        }
    }
}