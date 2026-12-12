using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NProveedorMaldonado
    {
        private DProveedorMaldonado dProveedorMaldonado = new DProveedorMaldonado();

        public List<Proveedor> ListarActivos()
        {
            return dProveedorMaldonado.ListarActivos();
        }
    }
}
