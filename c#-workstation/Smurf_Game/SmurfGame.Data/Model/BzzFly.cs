using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class BzzFly : Bug
{
    [Range(1, 500)]
    public int BuzzFrequencyHz { get; set; } = 120;
}