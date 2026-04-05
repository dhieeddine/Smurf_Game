using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public class Spider : Bug
{
    [Range(1, 100)]
    public int VenomPower { get; set; } = 10;
}