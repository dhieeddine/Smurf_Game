using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class Berry : Item
{
    [Range(1, 100)]
    public int HealthBoost { get; set; } = 15;

    public int? ConsumedByCreatureId { get; set; }

    public Creature? ConsumedByCreature { get; set; }
}