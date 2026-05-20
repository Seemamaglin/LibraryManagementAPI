using System;
using System.Collections.Generic;
using System.Linq;
using LibraryManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementAPI.Data
{
    public class LibraryDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }

        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>(e =>
            {
                e.ToTable("books");
                e.HasKey(b => b.Id);
                e.Property(b => b.Title).IsRequired().HasMaxLength(200);
                e.Property(b => b.Author).IsRequired().HasMaxLength(100);
                e.Property(b => b.ISBN).IsRequired().HasMaxLength(20);
                e.Property(b => b.PublicationYear).IsRequired();
                e.Property(b => b.AvailableCopies).HasDefaultValue(0);

                e.HasData(new Book()
                {
                    Id = 2,
                    Title = "Atomic Habits",
                    Author = "James Clear",
                    ISBN = "978-0735669309",
                    PublicationYear = 2018,
                    AvailableCopies = 3
                });
            });

            modelBuilder.Entity<Member>(e =>
            {
                e.ToTable("members");
                e.HasKey(m => m.MemberId);
                e.Property(m => m.FullName).IsRequired().HasMaxLength(100);
                e.Property(m => m.Email).IsRequired().HasMaxLength(100);
                e.Property(m => m.PhoneNumber).HasMaxLength(20);
                e.Property(m => m.MembershipDate).HasDefaultValueSql("CURRENT_DATE");

                e.HasData(new Member()
                {
                    MemberId = 1,
                    FullName = "Seema",
                    Email = "seema@gmail.com",
                    PhoneNumber = "1234567890",
                    MembershipDate = new DateTime(2024, 01, 01, 0, 0, 0, DateTimeKind.Utc)
                });
            });
        }
    }
    
}