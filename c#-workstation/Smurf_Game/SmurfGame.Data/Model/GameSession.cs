using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class GameSession
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string SessionName { get; set; } = string.Empty;

    [Required]
    public DifficultyLevel Difficulty { get; set; } = DifficultyLevel.Easy;

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;

    public ICollection<Creature> Creatures { get; set; } = new List<Creature>();

    public ICollection<Item> Items { get; set; } = new List<Item>();
}