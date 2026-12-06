using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IAreaDao
    {
        public Task<int> Crear(Area area);
        public Task<int> Actualizar(Area area);
        public Task<int> Eliminar(int idArea);
        public Task<Area> ObtenerPorId(int idArea);
        public Task<List<Area>> ObtenerTodos();
    }
}
