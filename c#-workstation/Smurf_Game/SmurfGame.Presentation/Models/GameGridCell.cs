using System.ComponentModel;

namespace SmurfGame.Presentation.Models;

public class GameGridCell : INotifyPropertyChanged
{
    private CellEntityType _entityType;
    private string _name = string.Empty;
    private string _spriteUrl = string.Empty;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int X { get; set; }

    public int Y { get; set; }

    public CellEntityType EntityType
    {
        get => _entityType;
        set
        {
            if (_entityType == value)
            {
                return;
            }

            _entityType = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(EntityType)));
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            if (_name == value)
            {
                return;
            }

            _name = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
        }
    }

    public string SpriteUrl
    {
        get => _spriteUrl;
        set
        {
            if (_spriteUrl == value)
            {
                return;
            }

            _spriteUrl = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SpriteUrl)));
        }
    }
}
