using System;

namespace CN.Entidades
{
    public class Permiso
    {
        public int PermisoId { get; }
        public int PerfilId { get; }
        public int ModuloId { get; }
        public bool PuedeVer { get; }
        public bool PuedeCrear { get; }
        public bool PuedeEditar { get; }
        public bool PuedeEliminar { get; }

        public Permiso(
            int permisoId,
            int perfilId,
            int moduloId,
            bool puedeVer,
            bool puedeCrear,
            bool puedeEditar,
            bool puedeEliminar)
        {
            if (perfilId <= 0)
                throw new ArgumentException("Debe seleccionar un perfil válido.", nameof(perfilId));

            if (moduloId <= 0)
                throw new ArgumentException("Debe seleccionar un módulo válido.", nameof(moduloId));

            PermisoId = permisoId;
            PerfilId = perfilId;
            ModuloId = moduloId;
            PuedeVer = puedeVer;
            PuedeCrear = puedeCrear;
            PuedeEditar = puedeEditar;
            PuedeEliminar = puedeEliminar;
        }
    }
}