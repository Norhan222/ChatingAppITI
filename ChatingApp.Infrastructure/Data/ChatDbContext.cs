using ChatingApp.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatingApp.Infrastructure.Data
{
    //public class ChatDbContext:IdentityDbContext<AppUser,IdentityRole<int>,int,
    //    IdentityUserClaim<int>,IdentityUserRole<int>, IdentityUserLogin<int>,
    //    IdentityRoleClaim<int>, IdentityUserToken<int>>
    public class ChatDbContext : IdentityDbContext<AppUser>
    {
        public DbSet<Message> Messages { get; set; }
        public DbSet<Photo> Photos { get; set; }
        public ChatDbContext(DbContextOptions<ChatDbContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Message>()
                   .HasOne(m => m.Sender)
                   .WithMany(a => a.MessagesSent)
                   .HasForeignKey(m => m.SenderId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Message>()
                   .HasOne(m => m.Recipient)
                   .WithMany(a => a.MessagesReceived)
                   .HasForeignKey(m => m.RecipientId)
                   .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<AppUser>()

                   .HasOne(a => a.Photo)
                   .WithOne(p => p.AppUser)
                   .HasForeignKey<Photo>(a => a.AppUserId)
                   .IsRequired();
            builder.Entity<Photo>()
                   .HasIndex(a => a.AppUserId)
                   .IsUnique();

            base.OnModelCreating(builder);
        }
    }
}
