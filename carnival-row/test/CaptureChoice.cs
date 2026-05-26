using Godot;

/// Quick capture — jumps straight to the Krill choice screen.
public partial class CaptureChoice : SceneTree
{
    private bool _started;

    public override void _Initialize()
    {
        var scene = GD.Load<PackedScene>("res://scenes/main.tscn");
        Root.AddChild(scene.Instantiate());
    }

    public override bool _Process(double delta)
    {
        if (!_started)
        {
            _started = true;
            // Jump directly to the choice node
            var engine = FindEngine();
            engine?.Call("StartDialogue", "choice_krill_map");
        }
        return false;
    }

    private Node? FindEngine()
    {
        foreach (var c in Root.GetChildren())
            if (c.Name == "DialogueEngine") return c;
        return null;
    }
}
