using Godot;

public partial class LevelSetup : Node
{
    public override void _Ready()
    {
        int doorCount = (int)GetMeta("door_count", 0);
        GameManager.Instance?.SetTotalDoors(doorCount);
        QueueFree();
    }
}
