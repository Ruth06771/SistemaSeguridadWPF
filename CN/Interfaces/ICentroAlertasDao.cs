using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface ICentroAlertasDao
    {
        public Task<int> Crear(CentroAlertas CentroAlertas);
        public Task<int> Actualizar(CentroAlertas CentroAlertas);
        public Task<int> Eliminar(int idCentroAlertas);
        public Task<CentroAlertas> ObtenerPorId(int idCentroAlertas);
        public Task<List<CentroAlertas>> ObtenerTodos();
    }
}
