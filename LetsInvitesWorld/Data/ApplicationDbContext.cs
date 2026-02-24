using LetsInvitesWorld.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace LetsInvitesWorld.Data
{
    public class ApplicationDbContext
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =========================
        // DbSets
        // =========================
        public DbSet<InviteTemplate> InviteTemplates { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<User_Plan> User_Plans { get; set; }
        public DbSet<Template> Templates { get; set; }
        public DbSet<Template_Field> Templates_Fields { get; set; }
        public DbSet<User_Invite> User_Invites { get; set; }
        public DbSet<Invite_Field> Invite_Fields { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Order_Item> Order_Items { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Invite_Field>()
                .HasOne<User_Invite>()
                .WithMany()
                .HasForeignKey(i => i.InviteId)
                .OnDelete(DeleteBehavior.Restrict); // 🔥 important

            modelBuilder.Entity<Invite_Field>()
                .HasOne(x => x.Invite)
                .WithMany(x => x.InviteFields)
                .HasForeignKey(x => x.InviteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Order_Item>()
                .HasOne(x => x.User_Invites)
                .WithMany()
                .HasForeignKey(x => x.InviteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Template>()
                .HasOne(t => t.InviteTemplate)
                .WithOne(i => i.Template)
                .HasForeignKey<InviteTemplate>(i => i.Id);

            modelBuilder.Entity<Template_Field>(entity =>
            {
                entity.Property(e => e.PosX)
                      .HasColumnType("decimal(18,10)");

                entity.Property(e => e.PosY)
                      .HasColumnType("decimal(18,10)");

                entity.Property(e => e.Width)
                      .HasColumnType("decimal(18,10)");

                entity.Property(e => e.Height)
                      .HasColumnType("decimal(18,10)");
            });
        }

    }
}
