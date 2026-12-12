namespace DatosMaldonado
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Infrastructure;

    public partial class SedesFitDBEntities : DbContext
    {
        public SedesFitDBEntities()
            : base("name=SedesFitDBEntities")
        {
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            throw new UnintentionalCodeFirstException();
        }

        public virtual DbSet<Franquicia> Franquicia { get; set; }
        public virtual DbSet<Distribuidor> Distribuidor { get; set; }
        public virtual DbSet<Sede> Sede { get; set; }
    }
}
