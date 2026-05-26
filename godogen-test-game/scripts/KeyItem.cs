using Godot;
using System.Collections.Generic;

public partial class KeyItem : Area2D
{
    [Export] public string KeyColor = "yellow";

    private static readonly Dictionary<string, Color> Colors = new Dictionary<string, Color>
    {
        {"yellow", new Color(1f, 0.85f, 0f)},
        {"green",  new Color(0.2f, 0.9f, 0.2f)},
        {"red",    new Color(1f, 0.2f, 0.2f)},
    };

    public override void _Ready()
    {
        var visual = GetNodeOrNull<ColorRect>("Visual");
        if (visual != null && Colors.TryGetValue(KeyColor, out var col))
            visual.Color = col;

        BodyEntered += OnBodyEntered;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is CharacterBody2D)
        {
            GameManager.Instance?.CollectKey(KeyColor);
            QueueFree();
        }
    }
}
