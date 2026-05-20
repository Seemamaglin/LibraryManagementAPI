using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementAPI.Services;

namespace LibraryManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class MembersController : ControllerBase
    {
        private readonly IMemberService _memberService;

        public MembersController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Member>> GetAllMembers()
        {
            var members = _memberService.GetAllMembers();
            return Ok(members);
        }

        [HttpGet("{id}")]
        public ActionResult<Member> GetMemberById(int id)
        {
            var member= _memberService.GetMemberById(id);
            if (member==null)
                return NotFound(new {message = $"Member with ID {id} not found."});
            return Ok(member);
        }

        [HttpPost]
        public ActionResult AddMember(CreateMemberDto memberDto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(memberDto.FullName))
                    return BadRequest(new { message = "FullName is required." });

                if (string.IsNullOrWhiteSpace(memberDto.Email))
                    return BadRequest(new { message = "Email is required." });

                if (string.IsNullOrWhiteSpace(memberDto.PhoneNumber))
                    return BadRequest(new { message = "PhoneNumber is required." });

                var member = new Member
                {
                    FullName = memberDto.FullName,
                    Email = memberDto.Email,
                    PhoneNumber = memberDto.PhoneNumber
                    // MembershipDate → DB default
                };

                _memberService.AddMember(member);

                return CreatedAtAction(
                    nameof(GetMemberById),
                    new { id = member.MemberId },
                    member
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while adding the member.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
    }
}