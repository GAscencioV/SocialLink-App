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
    public class ShipEntityConfiguration : IEntityTypeConfiguration<Ship>
    {
        public void Configure(EntityTypeBuilder<Ship> builder)
        {
            builder.HasKey(s => s.Id);
            builder.ToTable("Ships");

            builder.Property(s => s.PlayerId).IsRequired();
            builder.Property(s => s.GameId).IsRequired();
            builder.Property(s => s.Type).IsRequired();

            builder.HasOne(s => s.Game)
                .WithMany(bg => bg.Ships)
                .HasForeignKey(s => s.GameId);

            builder.HasOne(s => s.Player)
                .WithMany()
                .HasForeignKey(s => s.PlayerId);
        }
    }
}
