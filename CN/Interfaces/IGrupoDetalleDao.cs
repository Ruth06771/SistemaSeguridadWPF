using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IGrupoDetalleDao
    {
        public Task<int> Crear(GrupoDetalle GrupoDetalle);
        public Task<int> Actualizar(GrupoDetalle GrupoDetalle);
        public Task<int> Eliminar(int idGrupoDetalle);
        public Task<GrupoDetalle> ObtenerPorId(int idGrupoDetalle);
        public Task<List<GrupoDetalle>> ObtenerTodos();
    }
}
