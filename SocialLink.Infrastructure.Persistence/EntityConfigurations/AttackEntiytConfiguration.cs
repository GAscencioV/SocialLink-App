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
    public class AttackEntiytConfiguration : IEntityTypeConfiguration<Attack>
    {
        public void Configure(EntityTypeBuilder<Attack> builder)
        {
            builder.HasKey(a => a.Id);
            builder.ToTable("Attacks");

            builder.Property(a => a.GameId).IsRequired();
            builder.Property(a => a.AttackerId).IsRequired();
            builder.Property(a => a.AxisX).IsRequired();
            builder.Property(a => a.AxisY).IsRequired();
            builder.Property(a => a.IsHit).IsRequired();

            builder.HasOne(a => a.Game)
                .WithMany(g => g.Attacks)
                .HasForeignKey(a => a.GameId);

            builder.HasOne(a => a.Attacker)
                .WithMany(u => u.Attacks)
                .HasForeignKey(a => a.AttackerId);
        }
    }
}
