using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class RedPotion : Item
{
    [Range(typeof(decimal), "1.10", "5.00")]
    public decimal AmplifierMultiplier { get; set; } = 2.00m;

    public int? ConsumedBySmurfId { get; set; }

    public Smurf? ConsumedBySmurf { get; set; }
}