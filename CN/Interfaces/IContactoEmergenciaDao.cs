using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IContactoEmergenciaDao
    {
        public Task<int> Crear(ContactoEmergencia ContactoEmergencia);
        public Task<int> Actualizar(ContactoEmergencia ContactoEmergencia);
        public Task<int> Eliminar(int idContactoEmergencia);
        public Task<ContactoEmergencia> ObtenerPorId(int idContactoEmergencia);
        public Task<List<ContactoEmergencia>> ObtenerTodos();
    }
}
