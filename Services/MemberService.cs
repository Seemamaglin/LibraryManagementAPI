using LibraryManagementAPI.Interfaces;
using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository)
    {
        _memberRepository = memberRepository;
    }

    public IEnumerable<Member> GetAllMembers()
    {
        return _memberRepository.GetAll();
    }

    public Member? GetMemberById(int id)
    {
        return _memberRepository.GetById(id);
    }

    public void AddMember(Member member)
    {
        _memberRepository.Add(member);
    }
}