using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SocialLink.Core.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SocialLink.Infrastructure.Persistence.EntityConfigurations
{
    public class FriendshipEntityConfiguration : IEntityTypeConfiguration<Friendship>
    {
        public void Configure(EntityTypeBuilder<Friendship> builder)
        {
            builder.HasKey(f => f.Id);
            builder.ToTable("Frienships");

            builder.Property(f => f.UserAId).IsRequired();
            builder.Property(f => f.UserBId).IsRequired();

            builder.HasOne(f => f.UserA)
                .WithMany(u => u.FriendshipsAsUserA)
                .HasForeignKey(f => f.UserAId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(f => f.UserB)
                .WithMany(u => u.FriendshipsAsUserB)
                .HasForeignKey(f => f.UserBId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
