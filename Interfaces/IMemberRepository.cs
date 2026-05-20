using LibraryManagementAPI.Models;

namespace LibraryManagementAPI.Interfaces
{
    public interface IMemberRepository 
    {
        IEnumerable<Member> GetAll();
        Member? GetById(int id);
        void Add(Member member);
       
    }
}