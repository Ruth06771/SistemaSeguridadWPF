using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IMateriaDao
    {
        public Task<int> Crear(Materia materias);
        public Task<int> Actualizar(Materia materias);
        public Task<int> Eliminar(int idMaterias);
        public Task<Materia> ObtenerPorId(int idMaterias);
        public Task<List<Materia>> ObtenerTodos();
    }
}
