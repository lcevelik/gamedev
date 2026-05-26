using Godot;

public partial class BuildDoor : SceneBuilderBase
{
    public override void _Initialize()
    {
        GD.Print("Generating: door.tscn");

        var temp = new Node();
        var root = new StaticBody2D();
        root.Name = "Door";
        root.CollisionLayer = 8; // layer "doors"
        root.CollisionMask = 1;  // player
        temp.AddChild(root);

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(16, 64);
        shape.Shape = rect;
        root.AddChild(shape);

        var visual = new ColorRect();
        visual.Name = "Visual";
        visual.Size = new Vector2(16, 64);
        visual.Position = new Vector2(-8, -32);
        visual.Color = new Color(1.0f, 0.9f, 0.0f); // yellow — overridden at instance time
        root.AddChild(visual);

        root.SetScript(GD.Load("res://scripts/DoorItem.cs"));

        var rootNode = temp.GetChild(0);
        temp.RemoveChild(rootNode);
        temp.Free();

        PackAndSave(rootNode, "res://scenes/door.tscn");
    }
}
