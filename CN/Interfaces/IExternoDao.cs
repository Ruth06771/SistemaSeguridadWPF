using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IExternoDao
    {
        public Task<int> Crear(Externo externo);
        public Task<int> Actualizar(Externo externo);
        public Task<int> Eliminar(int idExterno);
        public Task<Externo> ObtenerPorId(int idExterno);
        public Task<List<Externo>> ObtenerTodos();
    }
}
