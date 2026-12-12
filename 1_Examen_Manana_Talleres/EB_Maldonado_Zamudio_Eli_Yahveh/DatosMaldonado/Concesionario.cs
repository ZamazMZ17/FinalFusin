namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Concesionario
    {
        public Concesionario()
        {
            this.Taller = new HashSet<Taller>();
        }

        public int IdConcesionario { get; set; }
        public string Nombre { get; set; }
        public string RUC { get; set; }
        public string Direccion { get; set; }
        public bool Eliminado { get; set; }

        public virtual ICollection<Taller> Taller { get; set; }
    }
}
