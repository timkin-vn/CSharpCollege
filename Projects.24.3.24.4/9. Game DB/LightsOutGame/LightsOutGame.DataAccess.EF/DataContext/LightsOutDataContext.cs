using LightsOutGame.DataAccess.EF.Entities;
using Microsoft.EntityFrameworkCore;

namespace LightsOutGame.DataAccess.EF.DataContext;

public class LightsOutDataContext(DbContextOptions<LightsOutDataContext> options) : DbContext(options)
{
    public DbSet<Player> Players => Set<Player>();

    public DbSet<Game> Games => Set<Game>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>(player =>
        {
            player.ToTable("players");
            player.Property(p => p.Id).HasColumnName("id");
            player.Property(p => p.Name).HasColumnName("name").HasMaxLength(50).IsRequired();
            player.Property(p => p.CreatedAt).HasColumnName("created_at");
            player.HasIndex(p => p.Name).IsUnique();
        });

        modelBuilder.Entity<Game>(game =>
        {
            game.ToTable("games", t => t.HasCheckConstraint("ck_games_size", "size BETWEEN 4 AND 7"));
            game.Property(g => g.Id).HasColumnName("id");
            game.Property(g => g.PlayerId).HasColumnName("player_id");
            game.Property(g => g.Size).HasColumnName("size");
            game.Property(g => g.Difficulty).HasColumnName("difficulty");
            game.Property(g => g.Lights).HasColumnName("lights").HasMaxLength(49).IsRequired();
            game.Property(g => g.History).HasColumnName("history").IsRequired();
            game.Property(g => g.MoveCount).HasColumnName("move_count");
            game.Property(g => g.ElapsedSeconds).HasColumnName("elapsed_seconds");
            game.Property(g => g.IsWon).HasColumnName("is_won");
            game.Property(g => g.CreatedAt).HasColumnName("created_at");
            game.Property(g => g.UpdatedAt).HasColumnName("updated_at");
            game.HasOne(g => g.Player)
                .WithMany(p => p.Games)
                .HasForeignKey(g => g.PlayerId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
