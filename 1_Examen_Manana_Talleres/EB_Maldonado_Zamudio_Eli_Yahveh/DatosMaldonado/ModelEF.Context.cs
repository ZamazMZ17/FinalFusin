namespace DatosMaldonado
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;

    public partial class TalleresDBEntities : DbContext
    {
        public TalleresDBEntities()
            : base("name=TalleresDBEntities")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<Concesionario> Concesionario { get; set; }
        public virtual DbSet<Proveedor> Proveedor { get; set; }
        public virtual DbSet<Taller> Taller { get; set; }
    }
}
