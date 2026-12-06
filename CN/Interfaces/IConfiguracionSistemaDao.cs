using System;
using System.Collections.Generic;
using System.Text;
using CN.Entidades;

namespace CN.Interfaces
{
    public interface IConfiguracionSistemaDao
    {
        public Task<int> Crear(ConfiguracionSistema ConfiguracionSistema);
        public Task<int> Actualizar(ConfiguracionSistema ConfiguracionSistema);
        public Task<int> Eliminar(int idConfiguracionSistema);
        public Task<ConfiguracionSistema> ObtenerPorId(int idConfiguracionSistema);
        public Task<List<ConfiguracionSistema>> ObtenerTodos();
    }
}
