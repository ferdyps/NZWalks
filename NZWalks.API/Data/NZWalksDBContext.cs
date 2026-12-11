using Microsoft.EntityFrameworkCore;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Data
{
    public class NZWalksDBContext : DbContext
    {
        public NZWalksDBContext(DbContextOptions<NZWalksDBContext> dbContextOptions):base(dbContextOptions)
        {
            
        }

        public DbSet<Difficulty> Difficulties { get; set; }
        public DbSet<Region> Regions { get; set; }
        public DbSet<Walk> Walks { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var difficulties = new List<Difficulty>
            {
                new Difficulty
                {
                    Id = Guid.Parse("54e9f3db-e79c-40ba-a0ce-9e49cd1a5ae1"),
                    Name = "Easy"
                },
                new Difficulty
                {
                    Id = Guid.Parse("17cbca09-16ef-460a-953f-863b2c752b8b"),
                    Name = "Medium"
                },
                new Difficulty
                {
                    Id = Guid.Parse("40a53169-0c94-4c8f-8008-e335aa4a9255"),
                    Name = "Hard"
                }
            };

            modelBuilder.Entity<Difficulty>().HasData(difficulties);

            var regions = new List<Region>
            {
                new Region
                {
                    Id = Guid.Parse("3efec142-7a01-41e4-b3a6-b2c491619ce5"),
                    Code = "AUK",
                    Name = "Auckland",
                    RegionImageUrl = "https://example.com/images/auckland.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("1b51a067-b207-4517-9d99-1aace5e30875"),
                    Code = "WGN",
                    Name = "Wellington",
                    RegionImageUrl = "https://example.com/images/wellington.jpg"
                },
                new Region
                {
                    Id = Guid.Parse("e8d86449-7696-4ba0-b802-65b35273095d"),
                    Code = "CHC",
                    Name = "Christchurch",
                    RegionImageUrl = "https://example.com/images/christchurch.jpg"
                }
            };

            modelBuilder.Entity<Region>().HasData(regions);
        }
    }
}
