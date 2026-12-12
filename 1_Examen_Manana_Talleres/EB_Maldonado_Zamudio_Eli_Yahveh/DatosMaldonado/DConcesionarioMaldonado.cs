using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DConcesionarioMaldonado
    {
        public List<Concesionario> ListarActivos()
        {
            List<Concesionario> lista = new List<Concesionario>();
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    lista = context.Concesionario.Where(x => x.Eliminado == false).OrderBy(x => x.Nombre).ToList();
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
