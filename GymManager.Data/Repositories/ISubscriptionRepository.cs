using GymManager.Data.Models;

namespace GymManager.Data.Repositories
{
    public interface ISubscriptionRepository
    {
        Task<List<Subscription>> GetAllAsync();
        Task<List<Subscription>> GetByMemberIdAsync(Guid memberId); // Всички абонаменти на един човек
        Task CreateAsync(Subscription subscription);
    }
}

