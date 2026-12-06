using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class ConfiguracionSistemaApiDao : IConfiguracionSistemaDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(ConfiguracionSistema config)
        {
            var dto = MapearADto(config);
            await _api.PostAsync<ConfiguracionSistemaDto, object>("api/TblConfiguracionSistema/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(ConfiguracionSistema config)
        {
            var dto = MapearADto(config);
            await _api.PutAsync<ConfiguracionSistemaDto, object>("api/TblConfiguracionSistema/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idConfig)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblConfiguracionSistema/Eliminar", new { lConfig_id = idConfig });
            return eliminado ? 1 : 0;
        }

        public async Task<List<ConfiguracionSistema>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<ConfiguracionSistemaDto>>("api/TblConfiguracionSistema/ObtenerTodos");
            if (dtos == null) return new List<ConfiguracionSistema>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<ConfiguracionSistema?> ObtenerPorId(int idConfig)
        {
            var dto = await _api.GetAsync<ConfiguracionSistemaDto>($"api/TblConfiguracionSistema/ObtenerPorId/{idConfig}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static ConfiguracionSistema MapearAEntidad(ConfiguracionSistemaDto dto)
        {
            return new ConfiguracionSistema(
                dto.lConfig_id,
                dto.lUsuarios_id,
                dto.sConfig_intentos_fallidos_bloqueo,
                dto.sConfig_inactividad_sesion,
                dto.sConfig_tolerancia_marcaje_minutos,
                dto.sConfig_tiempo_antipassck,
                dto.sConfig_alertas_intentos_denegados,
                dto.sConfig_fecha_actualizacion
            );
        }

        private static ConfiguracionSistemaDto MapearADto(ConfiguracionSistema entidad)
        {
            return new ConfiguracionSistemaDto
            {
                lConfig_id = entidad.ConfigId,
                lUsuarios_id = entidad.UsuarioId,
                sConfig_intentos_fallidos_bloqueo = entidad.IntentosFallidosBloqueo,
                sConfig_inactividad_sesion = entidad.InactividadSesion,
                sConfig_tolerancia_marcaje_minutos = entidad.ToleranciaMarcajeMinutos,
                sConfig_tiempo_antipassck = entidad.TiempoAntipassback,
                sConfig_alertas_intentos_denegados = entidad.AlertasIntentosDenegados,
                sConfig_fecha_actualizacion = entidad.FechaActualizacion
            };
        }
    }
}