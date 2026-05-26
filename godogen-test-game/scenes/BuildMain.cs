using Godot;
using System.Collections.Generic;

public partial class BuildMain : SceneBuilderBase
{
    // 64px tile size, 20 cols x 11 rows = 1280x704
    private const int TILE = 64;
    private const int COLS = 20;
    private const int ROWS = 11;

    // 0=floor, 1=wall, 2=player_start (treated as floor), Y=yellow_key, G=green_key,
    // R=red_key, y=yellow_door, g=green_door, r=red_door
    private static readonly string[] MAP = new string[]
    {
        "11111111111111111111",
        "12000001000100010001",
        "10110101010101010101",
        "10000Y00000000R00001",
        "10111011101011011101",
        "10000000y00g00000001",
        "10111011101011011101",
        "10010G00000000000001",
        "10111011r01011011101",
        "10000001000100010001",
        "11111111111111111111",
    };

    // Key colors
    private static readonly Dictionary<char, Color> KeyColors = new Dictionary<char, Color>
    {
        {'Y', new Color(1f, 0.85f, 0f)},  // yellow
        {'G', new Color(0.2f, 0.9f, 0.2f)}, // green
        {'R', new Color(1f, 0.2f, 0.2f)},   // red
    };
    private static readonly Dictionary<char, Color> DoorColors = new Dictionary<char, Color>
    {
        {'y', new Color(1f, 0.85f, 0f)},
        {'g', new Color(0.2f, 0.9f, 0.2f)},
        {'r', new Color(1f, 0.2f, 0.2f)},
    };
    private static readonly Dictionary<char, string> KeyColorNames = new Dictionary<char, string>
    {
        {'Y', "yellow"}, {'G', "green"}, {'R', "red"},
    };
    private static readonly Dictionary<char, string> DoorColorNames = new Dictionary<char, string>
    {
        {'y', "yellow"}, {'g', "green"}, {'r', "red"},
    };

    public override void _Initialize()
    {
        GD.Print("Generating: main.tscn");

        var root = new Node2D();
        root.Name = "Main";

        // Background
        var bg = new ColorRect();
        bg.Name = "Background";
        bg.Size = new Vector2(COLS * TILE, ROWS * TILE);
        bg.Color = new Color(0.1f, 0.1f, 0.15f);
        root.AddChild(bg);

        // Walls container
        var wallsNode = new Node2D();
        wallsNode.Name = "Walls";
        root.AddChild(wallsNode);

        int doorCount = 0;
        Vector2 playerStart = new Vector2(TILE + TILE / 2f, TILE + TILE / 2f);

        for (int row = 0; row < ROWS; row++)
        {
            for (int col = 0; col < COLS; col++)
            {
                char cell = MAP[row][col];
                float cx = col * TILE + TILE / 2f;
                float cy = row * TILE + TILE / 2f;

                if (cell == '1')
                {
                    AddWall(wallsNode, col, row);
                }
                else if (cell == '2')
                {
                    playerStart = new Vector2(cx, cy);
                }
                else if (KeyColors.ContainsKey(cell))
                {
                    AddKey(root, cx, cy, cell);
                }
                else if (DoorColors.ContainsKey(cell))
                {
                    AddDoor(wallsNode, cx, cy, cell);
                    doorCount++;
                }
            }
        }

        // Player
        var playerScene = GD.Load<PackedScene>("res://scenes/player.tscn");
        var player = playerScene.Instantiate<CharacterBody2D>();
        player.Name = "Player";
        player.Position = playerStart;
        root.AddChild(player);
        player.Owner = root;

        // HUD
        var hud = new CanvasLayer();
        hud.Name = "HUD";
        hud.Layer = 1;
        root.AddChild(hud);

        var control = new Control();
        control.Name = "Control";
        control.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        hud.AddChild(control);

        var keyLabel = new Label();
        keyLabel.Name = "KeyLabel";
        keyLabel.Text = "Keys: 0";
        keyLabel.Position = new Vector2(16, 16);
        keyLabel.AddThemeColorOverride("font_color", new Color(1f, 1f, 0.5f));
        keyLabel.AddThemeFontSizeOverride("font_size", 24);
        control.AddChild(keyLabel);

        var winLabel = new Label();
        winLabel.Name = "WinLabel";
        winLabel.Text = "YOU WIN!";
        winLabel.Visible = false;
        winLabel.HorizontalAlignment = HorizontalAlignment.Center;
        winLabel.VerticalAlignment = VerticalAlignment.Center;
        winLabel.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        winLabel.AddThemeColorOverride("font_color", new Color(0.2f, 1f, 0.4f));
        winLabel.AddThemeFontSizeOverride("font_size", 72);
        control.AddChild(winLabel);

        // Attach HUD script
        hud.SetScript(GD.Load("res://scripts/HUDController.cs"));

        // Camera — centered on the full maze (20×11 tiles × 64px = 1280×704)
        var camera = new Camera2D();
        camera.Name = "Camera2D";
        camera.Position = new Vector2(COLS * TILE / 2f, ROWS * TILE / 2f);
        root.AddChild(camera);

        // Attach GameManager setup script (inline via a child node) —
        // we use a simple Node that stores door count and calls GameManager at runtime
        var setup = new Node();
        setup.Name = "LevelSetup";
        setup.SetMeta("door_count", doorCount);
        root.AddChild(setup);
        // SetScript last — disposes C# wrapper, don't use `setup` after this
        root.GetChild(root.GetChildCount() - 1).SetScript(GD.Load("res://scripts/LevelSetup.cs"));

        PackAndSave(root, "res://scenes/main.tscn");
    }

    private void AddWall(Node2D parent, int col, int row)
    {
        var body = new StaticBody2D();
        body.Name = $"Wall_{col}_{row}";
        body.CollisionLayer = 2;
        body.CollisionMask = 0;
        body.Position = new Vector2(col * TILE + TILE / 2f, row * TILE + TILE / 2f);

        var shape = new CollisionShape2D();
        var rect = new RectangleShape2D();
        rect.Size = new Vector2(TILE, TILE);
        shape.Shape = rect;
        body.AddChild(shape);

        var visual = new ColorRect();
        visual.Size = new Vector2(TILE, TILE);
        visual.Position = new Vector2(-TILE / 2f, -TILE / 2f);
        visual.Color = new Color(0.35f, 0.35f, 0.45f);
        body.AddChild(visual);

        parent.AddChild(body);
    }

    private void AddKey(Node2D parent, float cx, float cy, char cell)
    {
        var keyScene = GD.Load<PackedScene>("res://scenes/key.tscn");
        var key = keyScene.Instantiate<Area2D>();
        key.Name = $"Key_{KeyColorNames[cell]}_{cx}_{cy}";
        key.Position = new Vector2(cx, cy);

        var rect = key.GetNodeOrNull<ColorRect>("Visual");
        if (rect != null) rect.Color = KeyColors[cell];

        // Set KeyColor export via property
        key.Set("KeyColor", KeyColorNames[cell]);

        parent.AddChild(key);
        key.Owner = parent.Owner ?? parent;
    }

    private void AddDoor(Node2D parent, float cx, float cy, char cell)
    {
        var doorScene = GD.Load<PackedScene>("res://scenes/door.tscn");
        var door = doorScene.Instantiate<StaticBody2D>();
        door.Name = $"Door_{DoorColorNames[cell]}_{cx}_{cy}";
        door.Position = new Vector2(cx, cy);

        var rect = door.GetNodeOrNull<ColorRect>("Visual");
        if (rect != null) rect.Color = DoorColors[cell];

        door.Set("DoorColor", DoorColorNames[cell]);

        parent.AddChild(door);
        door.Owner = parent.Owner ?? parent;
    }
}
