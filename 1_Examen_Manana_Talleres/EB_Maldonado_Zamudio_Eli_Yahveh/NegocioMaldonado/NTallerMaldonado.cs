using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NTallerMaldonado
    {
        private DTallerMaldonado dTallerMaldonado = new DTallerMaldonado();

        public String Registrar(Taller taller)
        {
            if (taller.FechaApertura.Date > DateTime.Today)
            {
                return "La fecha de apertura no puede ser mayor a la fecha actual";
            }
            if (dTallerMaldonado.ExisteCombinacion(taller.IdConcesionario, taller.IdProveedor, 0))
            {
                return "Ya existe un taller con ese concesionario y ese proveedor";
            }
            taller.Estado = "Activo";
            taller.FechaCierre = null;
            taller.Eliminado = false;
            return dTallerMaldonado.Registrar(taller);
        }

        public String Modificar(Taller taller)
        {
            Taller actual = dTallerMaldonado.BuscarPorId(taller.IdTaller);
            if (actual == null || actual.Eliminado)
            {
                return "No se encontró el taller";
            }
            if (taller.FechaApertura.Date > DateTime.Today)
            {
                return "La fecha de apertura no puede ser mayor a la fecha actual";
            }
            if (taller.Estado == "Cerrado")
            {
                if (taller.FechaCierre == null)
                {
                    return "Si el estado es Cerrado, la fecha de cierre es obligatoria";
                }
                if (taller.FechaCierre.Value.Date < taller.FechaApertura.Date)
                {
                    return "La fecha de cierre no puede ser menor a la fecha de apertura";
                }
            }
            else
            {
                taller.FechaCierre = null;
            }
            if (dTallerMaldonado.ExisteCombinacion(taller.IdConcesionario, taller.IdProveedor, taller.IdTaller))
            {
                return "Ya existe otro taller con ese concesionario y ese proveedor";
            }
            return dTallerMaldonado.Modificar(taller);
        }

        public String Eliminar(int id)
        {
            Taller actual = dTallerMaldonado.BuscarPorId(id);
            if (actual == null || actual.Eliminado)
            {
                return "No se encontró el taller";
            }
            if (actual.FechaCierre == null)
            {
                return "No se puede eliminar un taller sin fecha de cierre";
            }
            return dTallerMaldonado.Eliminar(id);
        }

        public Taller BuscarPorId(int id)
        {
            return dTallerMaldonado.BuscarPorId(id);
        }

        public List<TallerListadoMaldonado> ListarTodo()
        {
            return dTallerMaldonado.ListarTodo();
        }

        public List<TallerActivoMaldonado> ReporteActivos(int idProveedor)
        {
            return dTallerMaldonado.ReporteActivos(idProveedor);
        }

        public List<TallerCerradoMaldonado> ReporteCerrados(DateTime desde, DateTime hasta)
        {
            return dTallerMaldonado.ReporteCerrados(desde, hasta);
        }
    }
}
