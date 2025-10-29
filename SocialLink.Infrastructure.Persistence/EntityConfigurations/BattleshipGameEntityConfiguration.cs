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
    public class BattleshipGameEntityConfiguration : IEntityTypeConfiguration<BattleshipGame>
    {
        public void Configure(EntityTypeBuilder<BattleshipGame> builder)
        {
            builder.HasKey(bg => bg.Id);
            builder.ToTable("BattleshipGames");

            builder.Property(bg => bg.Player1Id).IsRequired();
            builder.Property(bg => bg.Player2Id).IsRequired();
            builder.Property(bg => bg.Status).IsRequired();
            builder.Property(bg => bg.CurrentTurnPlayerId).IsRequired();

            builder.HasOne(bg => bg.Player1)
                .WithMany(u => u.BattleshipGamesAsPlayer1)
                .HasForeignKey(bg => bg.Player1Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bg => bg.Player2)
                .WithMany(u => u.BattleshipGamesAsPlayer2)
                .HasForeignKey(bg => bg.Player2Id)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(bg => bg.Winner)
                .WithMany()
                .HasForeignKey(bg => bg.WinnerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
