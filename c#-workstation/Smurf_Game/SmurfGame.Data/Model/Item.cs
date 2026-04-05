using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public abstract class Item
{
    [Key]
    public int Id { get; set; }

    [Range(-10, 10)]
    public int InitialX { get; set; }

    [Range(-10, 10)]
    public int InitialY { get; set; }

    public int CurrentX { get; set; }

    public int CurrentY { get; set; }

    public bool IsConsumed { get; set; }

    public DateTime? ConsumedAt { get; set; }

    [Required]
    public int GameSessionId { get; set; }

    public GameSession? GameSession { get; set; }
}