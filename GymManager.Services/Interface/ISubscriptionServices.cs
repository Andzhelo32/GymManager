namespace GymManager.Services.Interfaces
{
    public interface ISubscriptionService
    {
        Task ActivateSubscriptionAsync(Guid memberId, string type);
    }
}
