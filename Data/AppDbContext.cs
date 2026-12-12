using Microsoft.EntityFrameworkCore;
using Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Model;

namespace Work_Immersion_CRUD___Gabriel_Salvador_J._Rebullida.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<learners> learners { get; set; }
        public DbSet<department> department { get; set; }
        public DbSet<grade_level> grade_level { get; set; }
        public DbSet<section> section { get; set; }
        public DbSet<religion> religion { get; set; }
        public DbSet<nationality> nationality { get; set; }
        public DbSet<parents> parents { get; set; }
        public DbSet<home_challenges> home_challenges { get; set; }
        public DbSet<challenges> challenges { get; set; }
        public DbSet<economic_status> economic_status { get; set; }
        public DbSet<language_use_home> language_use_home { get; set; }
        public DbSet<health_status> health_status { get; set; }
        public DbSet<health_exam> health_exam { get; set; }
        public DbSet<diseases_sickness_since_birth> diseases_sickness_since_birth { get; set; }
        public DbSet<immunization_test> immunization_test { get; set; }
        public DbSet<operation_undergone> operation_undergone { get; set; }
        public DbSet<physical_defects> physical_defects { get; set; }
        public DbSet<scholastic_achievement> scholastic_achievement { get; set; }
        public DbSet<teachers> teachers { get; set; }
    }
}
