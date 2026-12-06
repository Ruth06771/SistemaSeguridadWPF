using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface ILogsSistemasDao
    {
        public Task<int> Crear(LogSistemas LogsSistema);
        public Task<int> Actualizar(LogSistemas LogsSistema);
        public Task<int> Eliminar(int idLogsSistema);
        public Task<LogSistemas> ObtenerPorId(int idLogsSistema);
        public Task<List<LogSistemas>> ObtenerTodos();
    }
}
