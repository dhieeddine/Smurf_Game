using System.ComponentModel.DataAnnotations;

namespace SmurfGame.Data.Entities;

public abstract class Bug : Creature
{
    [Range(1, 10)]
    public int ThreatLevel { get; set; } = 1;
}