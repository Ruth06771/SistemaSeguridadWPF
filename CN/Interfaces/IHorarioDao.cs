using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IHorarioDao
    {
        public Task<int> Crear(Horario horario);
        public Task<int> Actualizar(Horario horario);
        public Task<int> Eliminar(int idHorario);
        public Task<Horario> ObtenerPorId(int idHorario);
        public Task<List<Horario>> ObtenerTodos();
    }
}
