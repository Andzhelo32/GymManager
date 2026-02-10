using GymManager.Data.Models;
using GymManager.Data.Repositories;
using GymManager.Services.Interfaces;

namespace GymManager.Services.Implementations
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IMemberRepository _memberRepo;
        private readonly ISubscriptionRepository _subRepo;

        // два инжектнати интерфейса (Dependency Injection)
        public SubscriptionService(IMemberRepository memberRepo, ISubscriptionRepository subRepo)
        {
            _memberRepo = memberRepo;
            _subRepo = subRepo;
        }

        public async Task ActivateSubscriptionAsync(Guid memberId, string type)
        {
            
            var member = await _memberRepo.GetByIdAsync(memberId);
            if (member == null)
            {
                throw new KeyNotFoundException($"Member with ID {memberId} does not exist.");
            }

           
            var subscription = new Subscription
            {
                Id = Guid.NewGuid(),
                MemberId = memberId,
                Type = type,
                StartDate = DateTime.UtcNow,
                EndDate = DateTime.UtcNow.AddMonths(1), 
                IsActive = true,
                Price = type == "Premium" ? 100 : 50 
            };

            
            await _subRepo.CreateAsync(subscription);
        }
    }
}