using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IAccesoPersonaDao
    {
        public Task<int> Crear(AccesoPersona AccesoPersona);
        public Task<int> Actualizar(AccesoPersona AccesoPersona);
        public Task<int> Eliminar(int idAccesoPersona);
        public Task<AccesoPersona> ObtenerPorId(int idAccesoPersona);
        public Task<List<AccesoPersona>> ObtenerTodos();
    }
}
