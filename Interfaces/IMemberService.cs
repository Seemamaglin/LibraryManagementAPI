
using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces
{
    public interface IMemberService
    {
        IEnumerable<Member> GetAllMembers();
        Member? GetMemberById(int id);
        void AddMember(Member member);
        
    }
}