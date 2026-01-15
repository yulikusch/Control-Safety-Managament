using Microsoft.EntityFrameworkCore;
using CSMS.Models;

namespace CSMS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<MasterVendor> MasterVendors { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<MasterDepartemen> MasterDepartemens { get; set; }
        public DbSet<MasterDivisi> MasterDivisis { get; set; }
        public DbSet<MasterJabatan> MasterJabatans { get; set; }
        public DbSet<KontrakVendor> KontrakVendors { get; set; }
        public DbSet<Pekerja> Pekerjas { get; set; }
        public DbSet<PenempatanPekerja> PenempatanPekerjas { get; set; }
        public DbSet<AbsensiHarian> AbsensiHarians { get; set; }
        public DbSet<RekapAbsensiBulanan> RekapAbsensiBulanans { get; set; }
        public DbSet<MasterKompetensi> MasterKompetensis { get; set; }
        public DbSet<StandarKompetensi> StandarKompetensis { get; set; }
        public DbSet<MapKompetensiJabatan> MapKompetensiJabatans { get; set; }
        public DbSet<SertifikatPekerja> SertifikatPekerjas { get; set; }
        public DbSet<TrainingPekerja> TrainingPekerjas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Additional configuration if needed
        }
    }
}
