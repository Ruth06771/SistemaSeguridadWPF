using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface ITiposAccesoDao
    {
        public Task<int> Crear(TiposAcceso TiposAcceso);
        public Task<int> Actualizar(TiposAcceso TiposAcceso);
        public Task<int> Eliminar(int idTiposAcceso);
        public Task<TiposAcceso> ObtenerPorId(int idTiposAcceso);
        public Task<List<TiposAcceso>> ObtenerTodos();
    }
}
