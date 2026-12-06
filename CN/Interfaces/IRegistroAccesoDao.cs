using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IRegistroAccesoDao
    {
        public Task<int> Crear(RegistroAcceso RegistroAcceso);
        public Task<int> Actualizar(RegistroAcceso RegistroAcceso);
        public Task<int> Eliminar(int idRegistroAcceso);
        public Task<RegistroAcceso> ObtenerPorId(int idRegistroAcceso);
        public Task<List<RegistroAcceso>> ObtenerTodos();
    }
}
