using Godot;

public partial class BuildKey : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: key.tscn");

        var temp = new Node();
        var root = new Area2D();
        root.Name = "Key";
        root.CollisionLayer = 4; // layer "keys"
        root.CollisionMask = 1;  // player
        temp.AddChild(root);

        var shape = new CollisionShape2D();
        var circle = new CircleShape2D();
        circle.Radius = 12f;
        shape.Shape = circle;
        root.AddChild(shape);

        var visual = new ColorRect();
        visual.Name = "Visual";
        visual.Size = new Vector2(24, 24);
        visual.Position = new Vector2(-12, -12);
        visual.Color = new Color(1.0f, 0.9f, 0.0f); // yellow — overridden at instance time
        root.AddChild(visual);

        root.SetScript(GD.Load("res://scripts/KeyItem.cs"));

        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/key.tscn");
    }
}
