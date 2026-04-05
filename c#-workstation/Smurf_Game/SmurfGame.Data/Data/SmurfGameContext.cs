using Microsoft.EntityFrameworkCore;
using SmurfGame.Data.Entities;

namespace SmurfGame.Data.Data;

public class SmurfGameContext : DbContext
{
    public SmurfGameContext(DbContextOptions<SmurfGameContext> options)
        : base(options)
    {
    }

    public DbSet<GameSession> GameSessions => Set<GameSession>();

    public DbSet<Creature> Creatures => Set<Creature>();

    public DbSet<Smurf> Smurfs => Set<Smurf>();

    public DbSet<Bug> Bugs => Set<Bug>();

    public DbSet<Spider> Spiders => Set<Spider>();

    public DbSet<BzzFly> BzzFlies => Set<BzzFly>();

    public DbSet<Item> Items => Set<Item>();

    public DbSet<Berry> Berries => Set<Berry>();

    public DbSet<RedPotion> RedPotions => Set<RedPotion>();

    public DbSet<BluePotion> BluePotions => Set<BluePotion>();

    public DbSet<BluePotionHealTarget> BluePotionHealTargets => Set<BluePotionHealTarget>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Creature>().UseTptMappingStrategy();
        modelBuilder.Entity<Item>().UseTptMappingStrategy();

        modelBuilder.Entity<Creature>()
            .HasCheckConstraint("CK_Creature_InitialX_Range", "[InitialX] BETWEEN -10 AND 10")
            .HasCheckConstraint("CK_Creature_InitialY_Range", "[InitialY] BETWEEN -10 AND 10")
            .HasCheckConstraint("CK_Creature_Health_Valid", "[Health] >= 0 AND [Health] <= [MaxHealth]");

        modelBuilder.Entity<Item>()
            .HasCheckConstraint("CK_Item_InitialX_Range", "[InitialX] BETWEEN -10 AND 10")
            .HasCheckConstraint("CK_Item_InitialY_Range", "[InitialY] BETWEEN -10 AND 10");

        modelBuilder.Entity<GameSession>()
            .HasMany(gs => gs.Creatures)
            .WithOne(c => c.GameSession)
            .HasForeignKey(c => c.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GameSession>()
            .HasMany(gs => gs.Items)
            .WithOne(i => i.GameSession)
            .HasForeignKey(i => i.GameSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Berry>()
            .HasOne(b => b.ConsumedByCreature)
            .WithMany(c => c.BerriesConsumed)
            .HasForeignKey(b => b.ConsumedByCreatureId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RedPotion>()
            .Property(rp => rp.AmplifierMultiplier)
            .HasPrecision(4, 2);

        modelBuilder.Entity<RedPotion>()
            .HasOne(rp => rp.ConsumedBySmurf)
            .WithMany(s => s.RedPotionsConsumed)
            .HasForeignKey(rp => rp.ConsumedBySmurfId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BluePotionHealTarget>()
            .HasKey(x => new { x.BluePotionId, x.CreatureId });

        modelBuilder.Entity<BluePotionHealTarget>()
            .HasOne(x => x.BluePotion)
            .WithMany(bp => bp.HealedTargets)
            .HasForeignKey(x => x.BluePotionId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<BluePotionHealTarget>()
            .HasOne(x => x.Creature)
            .WithMany(c => c.BluePotionHealTargets)
            .HasForeignKey(x => x.CreatureId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}