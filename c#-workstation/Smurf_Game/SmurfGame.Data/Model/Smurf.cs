using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class Smurf : Creature
{
    [Required]
    public SmurfSpecialty Specialty { get; set; } = SmurfSpecialty.Explorer;

    [Range(1, 20)]
    public int InventoryCapacity { get; set; } = 5;

    public ICollection<RedPotion> RedPotionsConsumed { get; set; } = new List<RedPotion>();
}