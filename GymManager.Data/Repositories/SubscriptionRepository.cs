using GymManager.Data.Models;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace GymManager.Data.Repositories
{
    public class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly IMongoCollection<Subscription> _subscriptions;

        public SubscriptionRepository(IOptionsMonitor<MongoDbSettings> settings)
        {
            var databaseSettings = settings.CurrentValue;
            var client = new MongoClient(databaseSettings.ConnectionString);
            var database = client.GetDatabase(databaseSettings.DatabaseName);

            _subscriptions = database.GetCollection<Subscription>("Subscriptions");
        }

        public async Task<List<Subscription>> GetAllAsync()
        {
            return await _subscriptions.Find(s => true).ToListAsync();
        }

        public async Task<List<Subscription>> GetByMemberIdAsync(Guid memberId)
        {
            
            return await _subscriptions.Find(s => s.MemberId == memberId).ToListAsync();
        }

        public async Task CreateAsync(Subscription subscription)
        {
            await _subscriptions.InsertOneAsync(subscription);
        }
    }
}
