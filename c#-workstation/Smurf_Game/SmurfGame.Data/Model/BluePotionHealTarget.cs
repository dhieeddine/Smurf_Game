using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class BluePotionHealTarget
{
    [Required]
    public int BluePotionId { get; set; }

    public BluePotion? BluePotion { get; set; }

    [Required]
    public int CreatureId { get; set; }

    public Creature? Creature { get; set; }

    [Range(1, 100)]
    public int HealedAmount { get; set; }

    public DateTime HealedAt { get; set; } = DateTime.UtcNow;
}