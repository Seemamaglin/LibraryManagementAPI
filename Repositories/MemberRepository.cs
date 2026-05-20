using LibraryManagementAPI.Data;
using LibraryManagementAPI.Models;
using LibraryManagementAPI.Interfaces;

using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;

namespace LibraryManagementAPI.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly LibraryDbContext _context;

    //Constructor 
    public MemberRepository(LibraryDbContext context)
    {
        _context = context;
    }

    public IEnumerable<Member> GetAll()
    {
        return _context.Members.ToList();
    }

    public Member? GetById(int id)
    {
        return _context.Members.FirstOrDefault(m => m.MemberId == id);
    }

    public void Add(Member member)
    {
        _context.Members.Add(member);
        _context.SaveChanges();
    }
}