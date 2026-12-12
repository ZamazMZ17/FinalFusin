using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class TallerCerradoMaldonado
    {
        public int IdTaller { get; set; }
        public String Nombre { get; set; }
        public String Concesionario { get; set; }
        public String Proveedor { get; set; }
        public Nullable<DateTime> FechaCierre { get; set; }
    }
}
