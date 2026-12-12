namespace DatosMaldonado
{
    using System;
    using System.Collections.Generic;

    public partial class Sede
    {
        public int IdSede { get; set; }
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Estado { get; set; }
        public System.DateTime FechaInauguracion { get; set; }
        public Nullable<System.DateTime> FechaClausura { get; set; }
        public int IdFranquicia { get; set; }
        public int IdDistribuidor { get; set; }
        public bool Eliminado { get; set; }

        public virtual Franquicia Franquicia { get; set; }
        public virtual Distribuidor Distribuidor { get; set; }
    }
}
