using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IPisosDao
    {
        public Task<int> Crear(Pisos pisos);
        public Task<int> Actualizar(Pisos pisos);
        public Task<int> Eliminar(int idPisos);
        public Task<Pisos> ObtenerPorId(int idPisos);
        public Task<List<Pisos>> ObtenerTodos();
    }
}
