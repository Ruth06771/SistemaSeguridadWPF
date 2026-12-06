using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IPerfilesDao
    {
        public Task<int> Crear(Perfil perfiles);
        public Task<int> Actualizar(Perfil perfiles);
        public Task<int> Eliminar(int idPerfiles);
        public Task<Perfil> ObtenerPorId(int idPerfiles);
        public Task<List<Perfil>> ObtenerTodos();
    }
}
