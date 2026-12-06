using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IPermisosDao
    {
        public Task<int> Crear(Permiso permisos);
        public Task<int> Actualizar(Permiso permisos);
        public Task<int> Eliminar(int idPermisos);
        public Task<Permiso> ObtenerPorId(int idPermisos);
        public Task<List<Permiso>> ObtenerTodos();
    }
}
