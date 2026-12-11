using Microsoft.EntityFrameworkCore;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {
        private readonly NZWalksDBContext dBContext;

        public SQLWalkRepository(NZWalksDBContext dBContext)
        {
            this.dBContext = dBContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
            await dBContext.Walks.AddAsync(walk);
            await dBContext.SaveChangesAsync();
            return walk;
        }

        public async Task<List<Walk>> GetAllAsync()
        {
            return await dBContext.Walks.Include(x => x.Difficulty).Include("Region").ToListAsync();
        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
            return await dBContext.Walks.Include(x=> x.Difficulty).Include(x=>x.Region).FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Walk?> UpdateAsync(Guid id, Walk walk)
        {
            var walkDomain = await dBContext.Walks.FindAsync(id);

            if (walkDomain == null) return null;

            walkDomain.Name = walk.Name;
            walkDomain.Description = walk.Description;
            walkDomain.DifficultyId = walk.DifficultyId;
            walkDomain.RegionId = walk.RegionId;
            walkDomain.WalkImageUrl = walk.WalkImageUrl;
            walkDomain.LengthInKm = walk.LengthInKm;

            await dBContext.SaveChangesAsync();
            return walkDomain;
        }

        public async Task<Walk> DeleteAsync(Guid id)
        {
            var walkDomain = await dBContext.Walks.FindAsync(id);
            if (walkDomain == null) return null;
            dBContext.Walks.Remove(walkDomain);
            await dBContext.SaveChangesAsync();
            return walkDomain;
        }
    }
}
