using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class BluePotion : Item
{
    [Range(1, 100)]
    public int GroupHealAmount { get; set; } = 25;

    [Range(1, 10)]
    public int EffectRadius { get; set; } = 2;

    public ICollection<BluePotionHealTarget> HealedTargets { get; set; } = new List<BluePotionHealTarget>();
}