using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IAcademicoDao
    {
        public Task<int> Crear(Academico Academicos);
        public Task<int> Actualizar(Academico Academicos);
        public Task<int> Eliminar(int idAcademico);
        public Task<Academico> ObtenerPorId(int idAcademico);
        public Task<List<Academico>> ObtenerTodos();
    }
}
