using Godot;
using System.Collections.Generic;

public partial class DoorItem : StaticBody2D
{
    [Export] public string DoorColor = "yellow";

    private static readonly Dictionary<string, Color> Colors = new Dictionary<string, Color>
    {
        {"yellow", new Color(1f, 0.85f, 0f)},
        {"green",  new Color(0.2f, 0.9f, 0.2f)},
        {"red",    new Color(1f, 0.2f, 0.2f)},
    };

    private CollisionShape2D _shape;
    private ColorRect _rect;
    private bool _opened = false;

    public override void _Ready()
    {
        _shape = GetNodeOrNull<CollisionShape2D>("@CollisionShape2D@2");
        if (_shape == null) _shape = GetNodeOrNull<CollisionShape2D>("");
        // Find CollisionShape2D by type fallback
        foreach (var child in GetChildren())
            if (child is CollisionShape2D cs) { _shape = cs; break; }

        _rect = GetNodeOrNull<ColorRect>("Visual");
        if (_rect == null)
            foreach (var child in GetChildren())
                if (child is ColorRect cr) { _rect = cr; break; }

        if (_rect != null && Colors.TryGetValue(DoorColor, out var col))
            _rect.Color = col;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.KeyCountChanged += OnKeyCountChanged;
        }
    }

    private void OnKeyCountChanged(int count)
    {
        if (_opened) return;
        if (GameManager.Instance != null && GameManager.Instance.HasKey(DoorColor))
        {
            Open();
        }
    }

    public void Open()
    {
        if (_opened) return;
        _opened = true;

        if (_shape != null)
            _shape.SetDeferred(CollisionShape2D.PropertyName.Disabled, true);

        if (_rect != null)
            _rect.Color = new Color(0.3f, 0.3f, 0.3f, 0.4f);

        GameManager.Instance?.OpenDoor(DoorColor);
    }
}
