using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NFranquiciaMaldonado
    {
        private DFranquiciaMaldonado dFranquiciaMaldonado = new DFranquiciaMaldonado();

        public List<Franquicia> ListarActivos()
        {
            return dFranquiciaMaldonado.ListarActivos();
        }
    }
}
