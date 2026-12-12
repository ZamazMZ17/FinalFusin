namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Distribuidor
    {
        public Distribuidor()
        {
            this.Sede = new HashSet<Sede>();
        }

        public int IdDistribuidor { get; set; }
        public string RUC { get; set; }
        public string RazonSocial { get; set; }
        public string Rubro { get; set; }
        public bool Eliminado { get; set; }

        public virtual ICollection<Sede> Sede { get; set; }
    }
}
