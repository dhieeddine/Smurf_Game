using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public abstract class Creature
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [Range(-10, 10)]
    public int InitialX { get; set; }

    [Range(-10, 10)]
    public int InitialY { get; set; }

    public int CurrentX { get; set; }

    public int CurrentY { get; set; }

    [Range(1, 500)]
    public int MaxHealth { get; set; } = 100;

    [Range(0, 500)]
    public int Health { get; set; } = 100;

    [Required]
    public int GameSessionId { get; set; }

    public GameSession? GameSession { get; set; }

    public ICollection<Berry> BerriesConsumed { get; set; } = new List<Berry>();

    public ICollection<BluePotionHealTarget> BluePotionHealTargets { get; set; } = new List<BluePotionHealTarget>();
}