namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Franquicia
    {
        public Franquicia()
        {
            this.Sede = new HashSet<Sede>();
        }

        public int IdFranquicia { get; set; }
        public string Nombre { get; set; }
        public string RUC { get; set; }
        public string PaisOrigen { get; set; }
        public bool Eliminado { get; set; }

        public virtual ICollection<Sede> Sede { get; set; }
    }
}
