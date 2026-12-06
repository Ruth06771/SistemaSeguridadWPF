using CD.DTOs;
using CN.Entidades;
using CN.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CD.Repositories
{
    public class CentroAlertasApiDao : ICentroAlertasDao
    {
        private readonly ApiClient _api = new();

        public async Task<int> Crear(CentroAlertas alerta)
        {
            var dto = MapearADto(alerta);
            await _api.PostAsync<CentroAlertasDto, object>("api/TblCentroAlertas/Crear", dto);
            return 1;
        }

        public async Task<int> Actualizar(CentroAlertas alerta)
        {
            var dto = MapearADto(alerta);
            await _api.PutAsync<CentroAlertasDto, object>("api/TblCentroAlertas/Actualizar", dto);
            return 1;
        }

        public async Task<int> Eliminar(int idCentroAlertas)
        {
            bool eliminado = await _api.DeleteWithBodyAsync("api/TblCentroAlertas/Eliminar", new { lCentroAlertas_id = idCentroAlertas });
            return eliminado ? 1 : 0;
        }

        public async Task<List<CentroAlertas>> ObtenerTodos()
        {
            var dtos = await _api.GetAsync<List<CentroAlertasDto>>("api/TblCentroAlertas/ObtenerTodos");
            if (dtos == null) return new List<CentroAlertas>();

            return dtos.Select(MapearAEntidad).ToList();
        }

        public async Task<CentroAlertas?> ObtenerPorId(int idCentroAlertas)
        {
            var dto = await _api.GetAsync<CentroAlertasDto>($"api/TblCentroAlertas/ObtenerPorId/{idCentroAlertas}");
            return dto == null ? null : MapearAEntidad(dto);
        }

        private static CentroAlertas MapearAEntidad(CentroAlertasDto dto)
        {
            return new CentroAlertas(
                dto.lCentroAlertas_id,
                dto.lArea_id,
                dto.lRegistro_accesos_id,
                dto.sCentroAlertas_fecha_hora
            );
        }

        private static CentroAlertasDto MapearADto(CentroAlertas entidad)
        {
            return new CentroAlertasDto
            {
                lCentroAlertas_id = entidad.CentroAlertaId,
                lArea_id = entidad.AreaId,
                lRegistro_accesos_id = entidad.RegistroAccesoId,
                sCentroAlertas_fecha_hora = entidad.FechaHora
            };
        }
    }
}