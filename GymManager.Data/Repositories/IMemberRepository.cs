using GymManager.Data.Models;

namespace GymManager.Data.Repositories
{
    public interface IMemberRepository
    {
        Task<List<Member>> GetAllAsync();
        Task<Member> GetByIdAsync(Guid id);
        Task CreateAsync(Member member);
        
    }
}
