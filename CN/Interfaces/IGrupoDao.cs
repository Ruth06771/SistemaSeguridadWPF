using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IGrupoDao
    {
        public Task<int> Crear(Grupo grupo);
        public Task<int> Actualizar(Grupo grupo);
        public Task<int> Eliminar(int idGrupo);
        public Task<Grupo> ObtenerPorId(int idGrupo);
        public Task<List<Grupo>> ObtenerTodos();
    }
}
