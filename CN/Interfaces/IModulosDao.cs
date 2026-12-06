using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IModulosDao
    {
        public Task<int> Crear(Modulo modulos);
        public Task<int> Actualizar(Modulo modulos);
        public Task<int> Eliminar(int idModulos);
        public Task<Modulo> ObtenerPorId(int idModulos);
        public Task<List<Modulo>> ObtenerTodos();
    }
}
