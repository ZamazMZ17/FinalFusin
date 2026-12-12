using DatosMaldonado;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NegocioMaldonado
{
    public class NSedeMaldonado
    {
        private DSedeMaldonado dSedeMaldonado = new DSedeMaldonado();

        public String Registrar(Sede sede)
        {
            if (sede.FechaInauguracion.Date > DateTime.Today)
            {
                return "La fecha de inauguración no puede ser mayor a la fecha actual";
            }
            if (dSedeMaldonado.ExisteCombinacion(sede.IdFranquicia, sede.IdDistribuidor, 0))
            {
                return "Ya existe una sede con esa franquicia y ese distribuidor";
            }
            sede.Estado = "Operativa";
            sede.FechaClausura = null;
            sede.Eliminado = false;
            return dSedeMaldonado.Registrar(sede);
        }

        public String Modificar(Sede sede)
        {
            Sede actual = dSedeMaldonado.BuscarPorId(sede.IdSede);
            if (actual == null || actual.Eliminado)
            {
                return "No se encontró la sede";
            }
            if (sede.FechaInauguracion.Date > DateTime.Today)
            {
                return "La fecha de inauguración no puede ser mayor a la fecha actual";
            }
            if (sede.Estado == "Clausurada")
            {
                if (sede.FechaClausura == null)
                {
                    return "Si el estado es Clausurada, la fecha de clausura es obligatoria";
                }
                if (sede.FechaClausura.Value.Date < sede.FechaInauguracion.Date)
                {
                    return "La fecha de clausura no puede ser menor a la fecha de inauguración";
                }
            }
            else
            {
                sede.FechaClausura = null;
            }
            if (dSedeMaldonado.ExisteCombinacion(sede.IdFranquicia, sede.IdDistribuidor, sede.IdSede))
            {
                return "Ya existe otra sede con esa franquicia y ese distribuidor";
            }
            return dSedeMaldonado.Modificar(sede);
        }

        public String Eliminar(int id)
        {
            Sede actual = dSedeMaldonado.BuscarPorId(id);
            if (actual == null || actual.Eliminado)
            {
                return "No se encontró la sede";
            }
            if (actual.FechaClausura == null)
            {
                return "No se puede eliminar una sede sin fecha de clausura";
            }
            return dSedeMaldonado.Eliminar(id);
        }

        public Sede BuscarPorId(int id)
        {
            return dSedeMaldonado.BuscarPorId(id);
        }

        public List<SedeListadoMaldonado> ListarTodo()
        {
            return dSedeMaldonado.ListarTodo();
        }

        public List<SedeActivoMaldonado> ReporteActivos(int idDistribuidor)
        {
            return dSedeMaldonado.ReporteActivos(idDistribuidor);
        }

        public List<SedeCerradoMaldonado> ReporteCerrados(DateTime desde, DateTime hasta)
        {
            return dSedeMaldonado.ReporteCerrados(desde, hasta);
        }
    }
}
