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
    public class CoordinateEntityConfiguration : IEntityTypeConfiguration<Coordinate>
    {
        public void Configure(EntityTypeBuilder<Coordinate> builder)
        {
            builder.HasKey(c => c.Id);
            builder.ToTable("Coordinates");

            builder.Property(c => c.X).IsRequired();
            builder.Property(c => c.Y).IsRequired();

            builder.HasOne(c => c.Ship)
                .WithMany(s => s.Coordinates)
                .HasForeignKey(c => c.ShipId);
        }
    }
}
