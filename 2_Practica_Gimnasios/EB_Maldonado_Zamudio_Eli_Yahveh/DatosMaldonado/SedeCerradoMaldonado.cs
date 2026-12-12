using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class SedeCerradoMaldonado
    {
        public int IdSede { get; set; }
        public String Nombre { get; set; }
        public String Franquicia { get; set; }
        public String Distribuidor { get; set; }
        public Nullable<DateTime> FechaClausura { get; set; }
    }
}
