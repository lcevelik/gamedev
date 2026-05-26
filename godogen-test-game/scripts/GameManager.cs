using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
    [Signal] public delegate void KeyCountChangedEventHandler(int count);
    [Signal] public delegate void GameWonEventHandler();

    private HashSet<string> _collectedKeys = new HashSet<string>();
    private int _totalDoors = 0;
    private int _openedDoors = 0;

    public static GameManager Instance { get; private set; }

    public override void _Ready()
    {
        Instance = this;
    }

    public void SetTotalDoors(int count)
    {
        _totalDoors = count;
    }

    public bool HasKey(string color)
    {
        return _collectedKeys.Contains(color);
    }

    public void CollectKey(string color)
    {
        _collectedKeys.Add(color);
        EmitSignal(SignalName.KeyCountChanged, _collectedKeys.Count);
    }

    public void OpenDoor(string color)
    {
        _collectedKeys.Remove(color);
        _openedDoors++;
        EmitSignal(SignalName.KeyCountChanged, _collectedKeys.Count);
        if (_totalDoors > 0 && _openedDoors >= _totalDoors)
            EmitSignal(SignalName.GameWon);
    }

    public int KeyCount => _collectedKeys.Count;

    public void Reset()
    {
        _collectedKeys.Clear();
        _openedDoors = 0;
        _totalDoors = 0;
    }
}
