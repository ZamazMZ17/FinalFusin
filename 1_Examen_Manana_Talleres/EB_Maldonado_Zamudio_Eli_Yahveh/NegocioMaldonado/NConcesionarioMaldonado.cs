using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NConcesionarioMaldonado
    {
        private DConcesionarioMaldonado dConcesionarioMaldonado = new DConcesionarioMaldonado();

        public List<Concesionario> ListarActivos()
        {
            return dConcesionarioMaldonado.ListarActivos();
        }
    }
}
