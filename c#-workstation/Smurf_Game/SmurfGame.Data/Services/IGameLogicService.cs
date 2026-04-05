using SmurfGame.Data.Entities;

namespace SmurfGame.Data.Services;

public interface IGameLogicService
{
    Task<GameSession> CreateSessionAsync(string sessionName, DifficultyLevel difficulty, CancellationToken cancellationToken = default);

    Task<Creature> MoveCreatureAsync(int creatureId, int newX, int newY, CancellationToken cancellationToken = default);

    Task<Creature> ApplyDamageAsync(int creatureId, int damage, CancellationToken cancellationToken = default);

    Task<Creature> ApplyHealAsync(int creatureId, int healAmount, CancellationToken cancellationToken = default);

    Task ConsumeBerryAsync(int berryId, int creatureId, CancellationToken cancellationToken = default);

    Task ConsumeRedPotionAsync(int redPotionId, int smurfId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BluePotionHealTarget>> ConsumeBluePotionAsync(int bluePotionId, CancellationToken cancellationToken = default);
}
