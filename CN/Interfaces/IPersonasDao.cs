using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IPersonasDao
    {
        public Task<int> Crear(Persona personas);
        public Task<int> Actualizar(Persona personas);
        public Task<int> Eliminar(int idPersonas);
        public Task<Persona> ObtenerPorId(int idPersonas);
        public Task<List<Persona >> ObtenerTodos();
    }
}
