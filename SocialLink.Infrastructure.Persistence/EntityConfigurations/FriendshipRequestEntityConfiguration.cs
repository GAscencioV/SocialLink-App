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
    public class FriendshipRequestEntityConfiguration : IEntityTypeConfiguration<FriendshipRequest>
    {
        public void Configure(EntityTypeBuilder<FriendshipRequest> builder)
        {
            builder.HasKey(fr => fr.Id);
            builder.ToTable("FriendshipRequests");

            builder.Property(fr => fr.Status).IsRequired();
            builder.Property(fr => fr.SenderId).IsRequired();
            builder.Property(fr => fr.ReceiverId).IsRequired();

            builder.HasOne(fr => fr.Sender)
                .WithMany(u => u.FriendshipsSent)
                .HasForeignKey(fr => fr.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(fr => fr.Receiver)
                .WithMany(u => u.FriendshipsReceived)
                .HasForeignKey(fr => fr.ReceiverId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
