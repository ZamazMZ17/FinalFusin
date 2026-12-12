using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatosMaldonado
{
    public class DTallerMaldonado
    {
        public String Registrar(Taller taller)
        {
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    context.Taller.Add(taller);
                    context.SaveChanges();
                }
                return "Registrado correctamente";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public String Modificar(Taller taller)
        {
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    Taller temp = context.Taller.Find(taller.IdTaller);
                    temp.Nombre = taller.Nombre;
                    temp.Direccion = taller.Direccion;
                    temp.Estado = taller.Estado;
                    temp.FechaApertura = taller.FechaApertura;
                    temp.FechaCierre = taller.FechaCierre;
                    temp.IdConcesionario = taller.IdConcesionario;
                    temp.IdProveedor = taller.IdProveedor;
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
                using (var context = new TalleresDBEntities())
                {
                    Taller temp = context.Taller.Find(id);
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

        public Taller BuscarPorId(int id)
        {
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    return context.Taller.Find(id);
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool ExisteCombinacion(int idConcesionario, int idProveedor, int idExcluir)
        {
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    return context.Taller.Any(x => x.Eliminado == false
                                              && x.IdConcesionario == idConcesionario
                                              && x.IdProveedor == idProveedor
                                              && x.IdTaller != idExcluir);
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<TallerListadoMaldonado> ListarTodo()
        {
            List<TallerListadoMaldonado> lista = new List<TallerListadoMaldonado>();
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    lista = context.Taller
                                   .Where(x => x.Eliminado == false)
                                   .OrderBy(x => x.IdTaller)
                                   .Select(x => new TallerListadoMaldonado
                                   {
                                       IdTaller = x.IdTaller,
                                       Nombre = x.Nombre,
                                       Concesionario = x.Concesionario.Nombre,
                                       Proveedor = x.Proveedor.RazonSocial,
                                       FechaApertura = x.FechaApertura,
                                       FechaCierre = x.FechaCierre,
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

        public List<TallerActivoMaldonado> ReporteActivos(int idProveedor)
        {
            List<TallerActivoMaldonado> lista = new List<TallerActivoMaldonado>();
            try
            {
                using (var context = new TalleresDBEntities())
                {
                    lista = context.Taller
                                   .Where(x => x.Eliminado == false && x.IdProveedor == idProveedor)
                                   .OrderBy(x => x.Nombre)
                                   .Select(x => new TallerActivoMaldonado
                                   {
                                       IdTaller = x.IdTaller,
                                       Nombre = x.Nombre,
                                       Direccion = x.Direccion,
                                       Concesionario = x.Concesionario.Nombre,
                                       Estado = x.Estado,
                                       FechaApertura = x.FechaApertura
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

        public List<TallerCerradoMaldonado> ReporteCerrados(DateTime desde, DateTime hasta)
        {
            List<TallerCerradoMaldonado> lista = new List<TallerCerradoMaldonado>();
            try
            {
                DateTime inicio = desde.Date;
                DateTime fin = hasta.Date;
                using (var context = new TalleresDBEntities())
                {
                    lista = context.Taller
                                   .Where(x => x.Eliminado == false && x.FechaCierre != null
                                            && x.FechaCierre >= inicio && x.FechaCierre <= fin)
                                   .OrderBy(x => x.FechaCierre)
                                   .Select(x => new TallerCerradoMaldonado
                                   {
                                       IdTaller = x.IdTaller,
                                       Nombre = x.Nombre,
                                       Concesionario = x.Concesionario.Nombre,
                                       Proveedor = x.Proveedor.RazonSocial,
                                       FechaCierre = x.FechaCierre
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
