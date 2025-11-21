using System.Data.Entity;


namespace WebAPICuboNextHire.Models
{
    public class CuboContext : DbContext
    {
        // Constructor que usa la cadena de conexión definida en Web.config
        public CuboContext() : base("name=CuboContext")
        {
            // Evitamos redundancia
            this.Configuration.LazyLoadingEnabled = false;
            this.Configuration.ProxyCreationEnabled = false;
        }

        // Tablas del modelo estrella
        public DbSet<Dimension_Empresa> Empresas { get; set; }
        public DbSet<Dimension_Estado> Estados { get; set; }
        public DbSet<Dimension_Habilidad> Habilidades { get; set; }
        public DbSet<Dimension_Municipio> Municipios { get; set; }
        public DbSet<Dimension_Plaza> Plazas { get; set; }
        public DbSet<Dimension_Postulante> Postulantes { get; set; }
        public DbSet<Dimension_Tiempo> Tiempos { get; set; }
        public DbSet<Hechos_Postulaciones> Hechos_Postulaciones { get; set; }

        // Evitamos pluralización de nombres en las tablas
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<System.Data.Entity.ModelConfiguration.Conventions.PluralizingTableNameConvention>();
            base.OnModelCreating(modelBuilder);
        }
    }
   
}