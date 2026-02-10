using GymManager.Data.Models;

namespace GymManager.Services.Interfaces
{
    public interface IMemberService
    {
        Task<List<Member>> GetAllMembersAsync();
        Task<Member> GetMemberByIdAsync(Guid id);
        Task RegisterMemberAsync(Member member);
    }
}
