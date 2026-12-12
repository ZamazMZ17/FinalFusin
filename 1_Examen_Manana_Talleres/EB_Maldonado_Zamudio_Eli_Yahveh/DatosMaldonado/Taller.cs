namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Taller
    {
        public int IdTaller { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; }
        public System.DateTime FechaApertura { get; set; }
        public Nullable<System.DateTime> FechaCierre { get; set; }
        public int IdConcesionario { get; set; }
        public int IdProveedor { get; set; }
        public bool Eliminado { get; set; }

        public virtual Concesionario Concesionario { get; set; }
        public virtual Proveedor Proveedor { get; set; }
    }
}
