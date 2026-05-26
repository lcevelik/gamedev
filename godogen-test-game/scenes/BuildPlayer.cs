using Godot;

public partial class BuildPlayer : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: player.tscn");

        var temp = new Node();
        var root = new CharacterBody2D();
        root.Name = "Player";
        root.CollisionLayer = 1; // layer "player"
        root.CollisionMask = 2 | 4 | 8; // walls + doors (keys handled by Area2D)
        temp.AddChild(root);

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(28, 28);
        shape.Shape = rect;
        root.AddChild(shape);

        var visual = new ColorRect();
        visual.Size = new Vector2(32, 32);
        visual.Position = new Vector2(-16, -16);
        visual.Color = new Color(0.2f, 0.8f, 1.0f); // cyan
        root.AddChild(visual);

        root.SetScript(GD.Load("res://scripts/PlayerController.cs"));

        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/player.tscn");
    }
}
