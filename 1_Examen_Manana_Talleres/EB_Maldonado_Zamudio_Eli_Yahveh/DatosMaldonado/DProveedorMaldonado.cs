using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DProveedorMaldonado
    {
        public List<Proveedor> ListarActivos()
        {
            List<Proveedor> lista = new List<Proveedor>();
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    lista = context.Proveedor.Where(x => x.Eliminado == false).OrderBy(x => x.RazonSocial).ToList();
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
