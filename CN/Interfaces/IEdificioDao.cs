using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IEdificioDao
    {
        public Task<int> Crear(Edificio edificios);
        public Task<int> Actualizar(Edificio edificios);
        public Task<int> Eliminar(int idEdificios);
        public Task<Edificio> ObtenerPorId(int idEdificios);
        public Task<List<Edificio>> ObtenerTodos();
    }
}
