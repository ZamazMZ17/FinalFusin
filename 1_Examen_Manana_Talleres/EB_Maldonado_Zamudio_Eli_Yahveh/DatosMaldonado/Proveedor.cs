namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Proveedor
    {
        public Proveedor()
        {
            this.Taller = new HashSet<Taller>();
        }

        public int IdProveedor { get; set; }
        public string RUC { get; set; }
        public string RazonSocial { get; set; }
        public string Especialidad { get; set; }
        public bool Eliminado { get; set; }

        public virtual ICollection<Taller> Taller { get; set; }
    }
}
