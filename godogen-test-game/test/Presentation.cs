using Godot;

public partial class Presentation : SceneTree
{
    private Node2D _scene;
    private Camera2D _cam;
    private CharacterBody2D _player;
    private int _frame = 0;
    private bool _camInitialized = false;

    // Maze is 20×11 tiles at 64px each = 1280×704
    // Waypoints guide player through corridors for visual proof
    private static readonly Vector2[] Waypoints = new Vector2[]
    {
        new Vector2(96,  96),
        new Vector2(96,  288),
        new Vector2(352, 288),
        new Vector2(352, 160),
        new Vector2(608, 160),
        new Vector2(608, 352),
        new Vector2(864, 352),
        new Vector2(864, 160),
        new Vector2(1120, 160),
        new Vector2(1120, 352),
        new Vector2(864, 352),
        new Vector2(608, 352),
        new Vector2(608, 544),
        new Vector2(352, 544),
        new Vector2(96,  544),
        new Vector2(96,  352),
        new Vector2(96,  96),
    };
    private int _waypointIdx = 0;

    public override void _Initialize()
    {
        _scene = GD.Load<PackedScene>("res://scenes/main.tscn").Instantiate<Node2D>();
        Root.AddChild(_scene);

        _player = _scene.GetNodeOrNull<CharacterBody2D>("Player");
        // Disable collision so the presentation can freely move the player along waypoints
        if (_player != null)
        {
            _player.CollisionLayer = 0;
            _player.CollisionMask  = 0;
        }

        _cam = new Camera2D();
        _cam.Name = "PresentationCamera";
        // Center on the full 1280×704 maze
        _cam.Position = new Vector2(640, 352);
        _cam.Zoom = new Vector2(1.0f, 1.0f);
        _scene.AddChild(_cam);
        // MakeCurrent called in _Process on first frame (tree must be settled)
    }

    public override bool _Process(double delta)
    {
        if (!_camInitialized && _cam.IsInsideTree())
        {
            _cam.MakeCurrent();
            _camInitialized = true;
        }

        _frame++;

        // Closed-loop waypoint steering — use GlobalPosition + ResetPhysicsInterpolation
        // to avoid physics interpolation overriding direct position sets
        if (_player != null && Waypoints.Length > 0)
        {
            var target = Waypoints[_waypointIdx % Waypoints.Length];
            var pos = _player.GlobalPosition;
            var diff = target - pos;
            if (diff.Length() < 10f)
                _waypointIdx = (_waypointIdx + 1) % Waypoints.Length;
            else
            {
                _player.GlobalPosition = pos + diff.Normalized() * (float)(200.0 * delta);
                _player.ResetPhysicsInterpolation();
            }
        }

        return false;
    }
}
