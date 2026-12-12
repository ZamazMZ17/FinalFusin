using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class TallerListadoMaldonado
    {
        public int IdTaller { get; set; }
        public String Nombre { get; set; }
        public String Concesionario { get; set; }
        public String Proveedor { get; set; }
        public DateTime FechaApertura { get; set; }
        public Nullable<DateTime> FechaCierre { get; set; }
        public String Estado { get; set; }
    }
}
