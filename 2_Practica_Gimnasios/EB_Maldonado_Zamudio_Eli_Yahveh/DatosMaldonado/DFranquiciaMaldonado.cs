using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DFranquiciaMaldonado
    {
        public List<Franquicia> ListarActivos()
        {
            List<Franquicia> lista = new List<Franquicia>();
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    lista = context.Franquicia.Where(x => x.Eliminado == false).OrderBy(x => x.Nombre).ToList();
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
