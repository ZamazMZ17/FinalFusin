using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DSedeMaldonado
    {
        public String Registrar(Sede sede)
        {
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    context.Sede.Add(sede);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Sede sede)
        {
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    Sede temp = context.Sede.Find(sede.IdSede);
                    temp.Nombre = sede.Nombre;
                    temp.Direccion = sede.Direccion;
                    temp.Estado = sede.Estado;
                    temp.FechaInauguracion = sede.FechaInauguracion;
                    temp.FechaClausura = sede.FechaClausura;
                    temp.IdFranquicia = sede.IdFranquicia;
                    temp.IdDistribuidor = sede.IdDistribuidor;
                    context.SaveChanges();
                }
                return "Modificado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Eliminar(int id)
        {
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    Sede temp = context.Sede.Find(id);
                    temp.Eliminado = true;
                    context.SaveChanges();
                }
                return "Eliminado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public Sede BuscarPorId(int id)
        {
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    return context.Sede.Find(id);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool ExisteCombinacion(int idFranquicia, int idDistribuidor, int idExcluir)
        {
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    return context.Sede.Any(x => x.Eliminado == false
                                              && x.IdFranquicia == idFranquicia
                                              && x.IdDistribuidor == idDistribuidor
                                              && x.IdSede != idExcluir);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<SedeListadoMaldonado> ListarTodo()
        {
            List<SedeListadoMaldonado> lista = new List<SedeListadoMaldonado>();
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    lista = context.Sede
                                   .Where(x => x.Eliminado == false)
                                   .OrderBy(x => x.IdSede)
                                   .Select(x => new SedeListadoMaldonado
                                   {
                                       IdSede = x.IdSede,
                                       Nombre = x.Nombre,
                                       Franquicia = x.Franquicia.Nombre,
                                       Distribuidor = x.Distribuidor.RazonSocial,
                                       FechaInauguracion = x.FechaInauguracion,
                                       FechaClausura = x.FechaClausura,
                                       Estado = x.Estado
                                   })
                                   .ToList();
                }
                return lista;
            }
            catch (Exception ex)
            {
                return lista;
            }
        }

        public List<SedeActivoMaldonado> ReporteActivos(int idDistribuidor)
        {
            List<SedeActivoMaldonado> lista = new List<SedeActivoMaldonado>();
            try
            {
                using (var context = new SedesFitDBEntities())
                {
                    lista = context.Sede
                                   .Where(x => x.Eliminado == false && x.IdDistribuidor == idDistribuidor)
                                   .OrderBy(x => x.Nombre)
                                   .Select(x => new SedeActivoMaldonado
                                   {
                                       IdSede = x.IdSede,
                                       Nombre = x.Nombre,
                                       Direccion = x.Direccion,
                                       Franquicia = x.Franquicia.Nombre,
                                       Estado = x.Estado,
                                       FechaInauguracion = x.FechaInauguracion
                                   })
                                   .ToList();
                }
                foreach (SedeActivoMaldonado r in lista)
                {
                    r.DiasFuncionamiento = (DateTime.Today - r.FechaInauguracion).Days;
                }
                return lista;
            }
            catch (Exception ex)
            {
                return lista;
            }
        }

        public List<SedeCerradoMaldonado> ReporteCerrados(DateTime desde, DateTime hasta)
        {
            List<SedeCerradoMaldonado> lista = new List<SedeCerradoMaldonado>();
            try
            {
                DateTime inicio = desde.Date;
                DateTime fin = hasta.Date;
                using (var context = new SedesFitDBEntities())
                {
                    lista = context.Sede
                                   .Where(x => x.Eliminado == false && x.FechaClausura != null
                                            && x.FechaClausura >= inicio && x.FechaClausura <= fin)
                                   .OrderBy(x => x.FechaClausura)
                                   .Select(x => new SedeCerradoMaldonado
                                   {
                                       IdSede = x.IdSede,
                                       Nombre = x.Nombre,
                                       Franquicia = x.Franquicia.Nombre,
                                       Distribuidor = x.Distribuidor.RazonSocial,
                                       FechaClausura = x.FechaClausura
                                   })
                                   .ToList();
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
