using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IUsuariosDao
    {
        public Task<int> Crear(Usuarios usuarios);
        public Task<int> Actualizar(Usuarios usuarios);
        public Task<int> Eliminar(int idUsuarios);
        public Task<Usuarios> ObtenerPorId(int idUsuarios);
        public Task<List<Usuarios>> ObtenerTodos();
    }
}
