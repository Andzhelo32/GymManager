using GymManager.Data.Models;
using Microsoft.Extensions.Options; 
using MongoDB.Driver;

namespace GymManager.Data.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly IMongoCollection<Member> _members;

       
        public MemberRepository(IOptionsMonitor<MongoDbSettings> settings)
        {
            var databaseSettings = settings.CurrentValue;
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);

            _members = database.GetCollection<Member>("Members");
        }

        public async Task<List<Member>> GetAllAsync()
        {
            return await _members.Find(m => true).ToListAsync();
        }

        public async Task<Member> GetByIdAsync(Guid id)
        {
            return await _members.Find(m => m.Id == id).FirstOrDefaultAsync();
        }

        public async Task CreateAsync(Member member)
        {
            await _members.InsertOneAsync(member);
        }
    }
}
