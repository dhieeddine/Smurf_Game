using Microsoft.EntityFrameworkCore;
using SmurfGame.Data.Data;
using SmurfGame.Data.Entities;

namespace SmurfGame.Data.Services;

public class GameLogicService : IGameLogicService
{
    private readonly SmurfGameContext _context;

    public GameLogicService(SmurfGameContext context)
    {
        _context = context;
    }

    public async Task<GameSession> CreateSessionAsync(string sessionName, DifficultyLevel difficulty, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(sessionName))
        {
            throw new ArgumentException("Session name is required.", nameof(sessionName));
        }

        var session = new GameSession
        {
            SessionName = sessionName.Trim(),
            Difficulty = difficulty,
            StartedAt = DateTime.UtcNow
        };

        _context.GameSessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);

        return session;
    }

    public async Task<Creature> MoveCreatureAsync(int creatureId, int newX, int newY, CancellationToken cancellationToken = default)
    {
        var creature = await _context.Creatures.FirstOrDefaultAsync(c => c.Id == creatureId, cancellationToken)
            ?? throw new InvalidOperationException($"Creature {creatureId} was not found.");

        creature.CurrentX = newX;
        creature.CurrentY = newY;

        await _context.SaveChangesAsync(cancellationToken);
        return creature;
    }

    public async Task<Creature> ApplyDamageAsync(int creatureId, int damage, CancellationToken cancellationToken = default)
    {
        if (damage <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damage), "Damage must be greater than 0.");
        }

        var creature = await _context.Creatures.FirstOrDefaultAsync(c => c.Id == creatureId, cancellationToken)
            ?? throw new InvalidOperationException($"Creature {creatureId} was not found.");

        creature.Health = Math.Max(0, creature.Health - damage);

        await _context.SaveChangesAsync(cancellationToken);
        return creature;
    }

    public async Task<Creature> ApplyHealAsync(int creatureId, int healAmount, CancellationToken cancellationToken = default)
    {
        if (healAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(healAmount), "Heal amount must be greater than 0.");
        }

        var creature = await _context.Creatures.FirstOrDefaultAsync(c => c.Id == creatureId, cancellationToken)
            ?? throw new InvalidOperationException($"Creature {creatureId} was not found.");

        creature.Health = Math.Min(creature.MaxHealth, creature.Health + healAmount);

        await _context.SaveChangesAsync(cancellationToken);
        return creature;
    }

    public async Task ConsumeBerryAsync(int berryId, int creatureId, CancellationToken cancellationToken = default)
    {
        var berry = await _context.Berries.FirstOrDefaultAsync(b => b.Id == berryId, cancellationToken)
            ?? throw new InvalidOperationException($"Berry {berryId} was not found.");

        if (berry.IsConsumed)
        {
            throw new InvalidOperationException($"Berry {berryId} has already been consumed.");
        }

        var creature = await _context.Creatures.FirstOrDefaultAsync(c => c.Id == creatureId, cancellationToken)
            ?? throw new InvalidOperationException($"Creature {creatureId} was not found.");

        if (berry.GameSessionId != creature.GameSessionId)
        {
            throw new InvalidOperationException("Berry and creature must be in the same game session.");
        }

        creature.Health = Math.Min(creature.MaxHealth, creature.Health + berry.HealthBoost);

        berry.IsConsumed = true;
        berry.ConsumedAt = DateTime.UtcNow;
        berry.ConsumedByCreatureId = creature.Id;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task ConsumeRedPotionAsync(int redPotionId, int smurfId, CancellationToken cancellationToken = default)
    {
        var redPotion = await _context.RedPotions.FirstOrDefaultAsync(r => r.Id == redPotionId, cancellationToken)
            ?? throw new InvalidOperationException($"Red potion {redPotionId} was not found.");

        if (redPotion.IsConsumed)
        {
            throw new InvalidOperationException($"Red potion {redPotionId} has already been consumed.");
        }

        var smurf = await _context.Smurfs.FirstOrDefaultAsync(s => s.Id == smurfId, cancellationToken)
            ?? throw new InvalidOperationException($"Smurf {smurfId} was not found.");

        if (redPotion.GameSessionId != smurf.GameSessionId)
        {
            throw new InvalidOperationException("Red potion and smurf must be in the same game session.");
        }

        var berryBoostReference = await _context.Berries
            .Where(b => b.GameSessionId == smurf.GameSessionId)
            .Select(b => (int?)b.HealthBoost)
            .FirstOrDefaultAsync(cancellationToken) ?? 10;

        var amplifiedHeal = Math.Max(1, (int)Math.Round(berryBoostReference * redPotion.AmplifierMultiplier, MidpointRounding.AwayFromZero));
        smurf.Health = Math.Min(smurf.MaxHealth, smurf.Health + amplifiedHeal);

        redPotion.IsConsumed = true;
        redPotion.ConsumedAt = DateTime.UtcNow;
        redPotion.ConsumedBySmurfId = smurf.Id;

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<BluePotionHealTarget>> ConsumeBluePotionAsync(int bluePotionId, CancellationToken cancellationToken = default)
    {
        var bluePotion = await _context.BluePotions.FirstOrDefaultAsync(bp => bp.Id == bluePotionId, cancellationToken)
            ?? throw new InvalidOperationException($"Blue potion {bluePotionId} was not found.");

        if (bluePotion.IsConsumed)
        {
            throw new InvalidOperationException($"Blue potion {bluePotionId} has already been consumed.");
        }

        var targets = await _context.Creatures
            .Where(c => c.GameSessionId == bluePotion.GameSessionId)
            .ToListAsync(cancellationToken);

        var healedTargets = new List<BluePotionHealTarget>();

        foreach (var creature in targets)
        {
            var missingHealth = creature.MaxHealth - creature.Health;
            if (missingHealth <= 0)
            {
                continue;
            }

            var healAmount = Math.Min(missingHealth, bluePotion.GroupHealAmount);
            creature.Health += healAmount;

            var healRecord = new BluePotionHealTarget
            {
                BluePotionId = bluePotion.Id,
                CreatureId = creature.Id,
                HealedAmount = healAmount,
                HealedAt = DateTime.UtcNow
            };

            healedTargets.Add(healRecord);
        }

        if (healedTargets.Count > 0)
        {
            _context.BluePotionHealTargets.AddRange(healedTargets);
        }

        bluePotion.IsConsumed = true;
        bluePotion.ConsumedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return healedTargets;
    }
}
