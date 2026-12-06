using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface ILectoresDao
    {
        public Task<int> Crear(Lector lectores);
        public Task<int> Actualizar(Lector lectores);
        public Task<int> Eliminar(int idLectores);
        public Task<Lector> ObtenerPorId(int idLectores);
        public Task<List<Lector>> ObtenerTodos();
    }
}
