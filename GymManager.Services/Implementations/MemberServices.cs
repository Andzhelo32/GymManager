using GymManager.Data.Models;
using GymManager.Data.Repositories;
using GymManager.Services.Interfaces;

namespace GymManager.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepo;

        public MemberService(IMemberRepository memberRepo)
        {
            _memberRepo = memberRepo;
        }

        public async Task<List<Member>> GetAllMembersAsync()
        {
            return await _memberRepo.GetAllAsync();
        }

        public async Task<Member> GetMemberByIdAsync(Guid id)
        {
            return await _memberRepo.GetByIdAsync(id);
        }

        public async Task RegisterMemberAsync(Member member)
        {
        
            member.RegistrationDate = DateTime.UtcNow;
            await _memberRepo.CreateAsync(member);
        }
    }
}
