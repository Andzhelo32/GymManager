using GymManager.Data.Models;
using GymManager.Services.Interfaces;
using GymManager.Web.DTOs;
using Mapster;
using Microsoft.AspNetCore.Mvc;

namespace GymManager.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var members = await _memberService.GetAllMembersAsync();

            // Мапване: List<Member> -> List<MemberResponse>
            var response = members.Adapt<List<MemberResponse>>();

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Register([FromBody] CreateMemberRequest request)
        {
            
            var memberEntity = request.Adapt<Member>();

            await _memberService.RegisterMemberAsync(memberEntity);

            var response = memberEntity.Adapt<MemberResponse>();
            return CreatedAtAction(nameof(GetAll), new { id = memberEntity.Id }, response);
        }
    }
}