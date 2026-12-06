using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IBloqueadosDao
    {
        public Task<int> Crear(Bloqueados bloqueados);
        public Task<int> Actualizar(Bloqueados bloqueados);
        public Task<int> Eliminar(int idbloqueados);
        public Task<Bloqueados> ObtenerPorId(int idbloqueados);
        public Task<List<Bloqueados>> ObtenerTodos();
    }
}
