using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IPasesEspecialesDao
    {
        public Task<int> Crear(PasesEspeciales pasesEspeciales);
        public Task<int> Actualizar(PasesEspeciales pasesEspeciales);
        public Task<int> Eliminar(int idPasesEspeciales);
        public Task<PasesEspeciales> ObtenerPorId(int idPasesEspeciales);
        public Task<List<PasesEspeciales>> ObtenerTodos();
    }
}
