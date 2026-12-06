using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IDetalleHorarioDao
    {
        public Task<int> Crear(DetalleHorario DetalleHorario);
        public Task<int> Actualizar(DetalleHorario DetalleHorario);
        public Task<int> Eliminar(int idDetalleHorario);
        public Task<DetalleHorario> ObtenerPorId(int idDetalleHorario);
        public Task<List<DetalleHorario>> ObtenerTodos();
    }
}
