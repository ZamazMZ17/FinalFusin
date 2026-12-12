using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NDistribuidorMaldonado
    {
        private DDistribuidorMaldonado dDistribuidorMaldonado = new DDistribuidorMaldonado();

        public List<Distribuidor> ListarActivos()
        {
            return dDistribuidorMaldonado.ListarActivos();
        }
    }
}
