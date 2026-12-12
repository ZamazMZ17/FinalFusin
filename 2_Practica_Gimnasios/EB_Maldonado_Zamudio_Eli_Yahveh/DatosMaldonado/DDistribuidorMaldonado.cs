using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DDistribuidorMaldonado
    {
        public List<Distribuidor> ListarActivos()
        {
            List<Distribuidor> lista = new List<Distribuidor>();
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    lista = context.Distribuidor.Where(x => x.Eliminado == false).OrderBy(x => x.RazonSocial).ToList();
                }
                return lista;
            }
            catch (Exception ex)
            {
                return lista;
            }
        }
    }
}
