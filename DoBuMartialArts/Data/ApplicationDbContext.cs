using DoBuMartialArts.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DoBuMartialArts.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MembershipPlan> MembershipPlans { get; set; }
        public DbSet<MartialClass> MartialClasses { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Membership> Memberships { get; set; }

    }
}
