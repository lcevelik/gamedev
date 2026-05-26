using Godot;
using System.Collections.Generic;

/// Sidescroller level builder.
/// Rooms with assigned assets get tiled sprite backgrounds.
/// Remaining rooms use procedural drawing only.
public partial class RoomScene : Node2D
{
    public const int RoomWidthPx  = 3000;
    public const int RoomHeightPx = 600;
    public const int GroundY      = 480;
    public const int TileSize     = 32; // kept for API compat

    public enum RoomId
    {
        Apartment, CarnivalRow, Docklands, BlackRow, Underneath,
        Apothecary, TetterbyHotel, FinistereCrossing, Precinct6
    }

    public static readonly Dictionary<RoomId, Vector2> PlayerStart = new()
    {
        [RoomId.Apartment]          = new Vector2(120f, 460f),
        [RoomId.CarnivalRow]        = new Vector2(120f, 460f),
        [RoomId.Docklands]          = new Vector2(120f, 460f),
        [RoomId.BlackRow]           = new Vector2(120f, 460f),
        [RoomId.Underneath]         = new Vector2(120f, 460f),
        [RoomId.Apothecary]         = new Vector2(120f, 460f),
        [RoomId.TetterbyHotel]      = new Vector2(120f, 460f),
        [RoomId.FinistereCrossing]  = new Vector2(120f, 460f),
        [RoomId.Precinct6]          = new Vector2(120f, 460f),
    };

    // ── Platform definitions ──────────────────────────────────────────
    private readonly record struct PlatDef(float X, float Y, float W, float H = 20f);

    private static readonly Dictionary<RoomId, PlatDef[]> RoomPlatforms = new()
    {
        [RoomId.Apartment] = new PlatDef[]
        {
            new(200f, 380f, 180f), new(500f, 320f, 140f),
            new(820f, 370f, 180f), new(1200f, 310f, 160f),
            new(1600f, 360f, 160f), new(2000f, 340f, 180f),
            new(2400f, 380f, 160f), new(2700f, 320f, 140f),
        },
        [RoomId.CarnivalRow] = new PlatDef[]
        {
            new(300f, 400f, 100f), new(700f, 340f, 120f),
            new(1100f, 360f, 140f), new(1600f, 300f, 120f),
            new(2000f, 380f, 130f), new(2200f, 340f, 120f),
            new(2600f, 360f, 140f),
        },
        [RoomId.Docklands] = new PlatDef[]
        {
            new(200f, 420f, 140f), new(500f, 360f, 100f),
            new(900f, 400f, 170f), new(1400f, 340f, 160f),
            new(1800f, 380f, 140f), new(2300f, 350f, 150f),
        },
        [RoomId.BlackRow] = new PlatDef[]
        {
            new(300f, 390f, 150f), new(700f, 330f, 130f),
            new(1100f, 360f, 160f), new(1600f, 310f, 140f),
            new(2100f, 370f, 150f), new(2600f, 340f, 130f),
        },
        [RoomId.Underneath] = new PlatDef[]
        {
            new(250f, 400f, 140f), new(600f, 340f, 120f),
            new(1000f, 370f, 150f), new(1500f, 310f, 130f),
            new(1900f, 360f, 140f), new(2400f, 390f, 130f),
        },
        [RoomId.Apothecary] = new PlatDef[]
        {
            new(300f, 380f, 140f), new(700f, 320f, 120f),
            new(1100f, 360f, 140f), new(1600f, 300f, 130f),
            new(2100f, 370f, 140f), new(2600f, 340f, 120f),
        },
        [RoomId.TetterbyHotel] = new PlatDef[]
        {
            new(400f, 360f, 200f), new(900f, 300f, 150f),
            new(1500f, 360f, 180f), new(2000f, 280f, 200f),
            new(2500f, 340f, 160f),
        },
        [RoomId.FinistereCrossing] = new PlatDef[]
        {
            new(300f, 380f, 160f), new(700f, 320f, 140f),
            new(1200f, 360f, 160f), new(1700f, 300f, 140f),
            new(2200f, 360f, 150f), new(2700f, 340f, 130f),
        },
        [RoomId.Precinct6] = new PlatDef[]
        {
            new(300f, 390f, 150f), new(700f, 330f, 130f),
            new(1100f, 360f, 150f), new(1600f, 310f, 130f),
            new(2100f, 370f, 140f), new(2600f, 340f, 120f),
        },
    };

    // ── Background layer definitions ──────────────────────────────────
    // Path = full res:// path. ImgH = texture height in px. ZIdx = draw order (more negative = further back).
    private readonly record struct BgLayerDef(string Path, int ImgH, int ZIdx);

    private static readonly Dictionary<RoomId, BgLayerDef[]> RoomBgLayers = new()
    {
        // BlackRow — Gothic Horror (dark city + clouds), 256×176 px each
        [RoomId.BlackRow] = new BgLayerDef[]
        {
            new("res://assets/Gothicvania/Environments/Gothic-Horror-Files/PNG/layers/clouds.png", 176, -23),
            new("res://assets/Gothicvania/Environments/Gothic-Horror-Files/PNG/layers/town.png",   176, -20),
        },

        // Docklands — Grunge tileset strip (576×160 px), tiled as single BG layer
        [RoomId.Docklands] = new BgLayerDef[]
        {
            new("res://assets/Gothicvania/Environments/grunge-tileset-files-web/grunge-tileset.png", 160, -20),
        },

        // TetterbyHotel — Another World (fantasy towers), 256×176 px each
        [RoomId.TetterbyHotel] = new BgLayerDef[]
        {
            new("res://assets/Warped/Environments/another-world/PNG/layered/sky.png",         176, -23),
            new("res://assets/Warped/Environments/another-world/PNG/layered/back-towers.png", 176, -21),
            new("res://assets/Warped/Environments/another-world/PNG/layered/composed-bg.png", 176, -20),
        },

        // CarnivalRow — Gothic street environment (384×288 px each)
        [RoomId.CarnivalRow] = new BgLayerDef[]
        {
            new("res://assets/PNG/environment/layers/background.png",   288, -22),
            new("res://assets/PNG/environment/layers/middleground.png", 288, -20),
        },

        // Apothecary — Alien/otherworldly environment (back 192×176, structures 416×176)
        [RoomId.Apothecary] = new BgLayerDef[]
        {
            new("res://assets/Warped/Environments/alien-environment/PNG/layers/background.png",      176, -22),
            new("res://assets/Warped/Environments/alien-environment/PNG/layers/back-structures.png", 176, -20),
        },
    };

    // ── Per-room sky colour ───────────────────────────────────────────
    private static Color SkyColor(RoomId id) => id switch
    {
        RoomId.Underneath        => new Color(0.02f, 0.02f, 0.04f),
        RoomId.Docklands         => new Color(0.04f, 0.05f, 0.04f),
        RoomId.BlackRow          => new Color(0.04f, 0.03f, 0.06f),
        RoomId.TetterbyHotel     => new Color(0.06f, 0.04f, 0.08f),
        RoomId.CarnivalRow       => new Color(0.05f, 0.04f, 0.10f),
        RoomId.Apothecary        => new Color(0.03f, 0.05f, 0.08f),
        RoomId.FinistereCrossing => new Color(0.05f, 0.04f, 0.09f),
        _                        => new Color(0.06f, 0.04f, 0.08f),
    };

    // ── Per-room ground colour ────────────────────────────────────────
    private static readonly Color[] GroundColors =
    {
        new Color(0.14f, 0.10f, 0.08f), // Apartment
        new Color(0.10f, 0.09f, 0.08f), // CarnivalRow
        new Color(0.10f, 0.11f, 0.13f), // Docklands
        new Color(0.08f, 0.06f, 0.08f), // BlackRow
        new Color(0.06f, 0.07f, 0.09f), // Underneath
        new Color(0.10f, 0.08f, 0.05f), // Apothecary
        new Color(0.12f, 0.08f, 0.06f), // TetterbyHotel
        new Color(0.10f, 0.09f, 0.08f), // FinistereCrossing
        new Color(0.08f, 0.09f, 0.10f), // Precinct6
    };

    // ── Procedural silhouettes (only for rooms without asset backgrounds) ──
    private readonly record struct BuildingDef(float X, float YBottom, float W, float H);

    private static readonly Dictionary<RoomId, BuildingDef[]> RoomBuildings = new()
    {
        [RoomId.FinistereCrossing] = new BuildingDef[]
        {
            new(0f,    GroundY, 100f, 280f), new(160f, GroundY, 80f,  240f),
            new(300f,  GroundY, 120f, 300f), new(500f, GroundY, 90f,  260f),
            new(660f,  GroundY, 110f, 290f), new(850f, GroundY, 75f,  220f),
            new(1000f, GroundY, 130f, 310f), new(1200f,GroundY, 95f,  270f),
            new(1400f, GroundY, 115f, 295f), new(1600f,GroundY, 85f,  250f),
            new(1760f, GroundY, 105f, 280f), new(1950f,GroundY, 90f,  265f),
            new(2120f, GroundY, 125f, 305f), new(2330f,GroundY, 80f,  240f),
            new(2490f, GroundY, 110f, 290f), new(2700f,GroundY, 150f, 330f),
        },
    };

    private RoomId    _id;
    private PlatDef[] _platforms   = System.Array.Empty<PlatDef>();
    private Color     _groundColor;
    private Color     _platformColor;
    private bool      _hasAssetBg;

    // ── Public API ────────────────────────────────────────────────────
    public string[] GetGrid() => System.Array.Empty<string>();

    public void LoadRoom(RoomId id)
    {
        _id            = id;
        _platforms     = RoomPlatforms.TryGetValue(id, out var p) ? p : System.Array.Empty<PlatDef>();
        _groundColor   = GroundColors[(int)id];
        _platformColor = new Color(
            Mathf.Min(_groundColor.R * 1.6f, 1f),
            Mathf.Min(_groundColor.G * 1.6f, 1f),
            Mathf.Min(_groundColor.B * 1.6f, 1f));

        foreach (Node c in GetChildren()) c.QueueFree();

        BuildBackground(id);
        BuildCollision();
        QueueRedraw();
    }

    // ── Background: sky rect + tiled sprite layers ────────────────────
    private void BuildBackground(RoomId id)
    {
        // Always add a solid sky colour rect behind everything
        var sky = new ColorRect
        {
            Color    = SkyColor(id),
            Position = Vector2.Zero,
            Size     = new Vector2(RoomWidthPx, GroundY),
            ZIndex   = -30,
        };
        AddChild(sky);

        _hasAssetBg = RoomBgLayers.TryGetValue(id, out var layers);
        if (!_hasAssetBg || layers == null) return;

        foreach (var layer in layers)
        {
            var tex = ResourceLoader.Load<Texture2D>(layer.Path);
            if (tex == null)
            {
                GD.PushWarning($"RoomScene: missing bg texture {layer.Path}");
                continue;
            }

            int   tw    = tex.GetWidth();
            float yTop  = GroundY - layer.ImgH;
            int   count = Mathf.CeilToInt((float)RoomWidthPx / tw) + 1;

            for (int i = 0; i < count; i++)
            {
                var s = new Sprite2D
                {
                    Texture  = tex,
                    Position = new Vector2(i * tw + tw * 0.5f, yTop + layer.ImgH * 0.5f),
                    ZIndex   = layer.ZIdx,
                };
                AddChild(s);
            }
        }
    }

    // ── Collision: ground + platforms ────────────────────────────────
    private void BuildCollision()
    {
        AddPlatformBody(0f, GroundY, RoomWidthPx, 120f);
        foreach (var pl in _platforms)
            AddPlatformBody(pl.X, pl.Y, pl.W, pl.H);
    }

    private void AddPlatformBody(float x, float y, float w, float h)
    {
        var body  = new StaticBody2D();
        var shape = new CollisionShape2D();
        var rect  = new RectangleShape2D { Size = new Vector2(w, h) };
        shape.Shape    = rect;
        shape.Position = new Vector2(x + w * 0.5f, y + h * 0.5f);
        body.AddChild(shape);
        AddChild(body);
    }

    // ── Draw: sky gradient (no-asset rooms), silhouettes, ground, platforms ──
    public override void _Draw()
    {
        // For rooms without asset backgrounds, draw a sky gradient on top of the solid ColorRect
        if (!_hasAssetBg)
        {
            var skyBase = SkyColor(_id);
            var skyMid  = new Color(skyBase.R * 1.8f, skyBase.G * 1.8f, skyBase.B * 2.0f);
            int bands   = 12;
            for (int i = 0; i < bands; i++)
            {
                float t = i / (float)bands;
                DrawRect(new Rect2(0, t * GroundY, RoomWidthPx, GroundY / (float)bands + 1f),
                         skyBase.Lerp(skyMid, t));
            }

            // Procedural building silhouettes
            if (RoomBuildings.TryGetValue(_id, out var buildings))
            {
                var bCol = new Color(
                    skyBase.R * 0.5f + 0.04f,
                    skyBase.G * 0.5f + 0.03f,
                    skyBase.B * 0.5f + 0.06f);
                foreach (var b in buildings)
                    DrawRect(new Rect2(b.X, b.YBottom - b.H, b.W, b.H), bCol);
            }
        }

        // Room detail overlays (interior furnishings, cave elements, etc.)
        DrawRoomDetails();

        // Ground fill + top edge
        DrawRect(new Rect2(0, GroundY, RoomWidthPx, 120), _groundColor);
        DrawRect(new Rect2(0, GroundY, RoomWidthPx, 3),
                 new Color(_platformColor.R, _platformColor.G, _platformColor.B, 0.8f));

        // Platforms
        foreach (var pl in _platforms)
        {
            DrawRect(new Rect2(pl.X, pl.Y, pl.W, pl.H), _platformColor);
            DrawRect(new Rect2(pl.X, pl.Y, pl.W, 3),
                     new Color(_platformColor.R * 1.4f, _platformColor.G * 1.4f, _platformColor.B * 1.4f, 0.9f));
        }
    }

    private void DrawRoomDetails()
    {
        var accentA = new Color(_platformColor.R * 1.2f, _platformColor.G * 1.0f, _platformColor.B * 0.7f, 0.7f);
        var accentB = new Color(_platformColor.R * 0.8f, _platformColor.G * 0.9f, _platformColor.B * 1.2f, 0.5f);

        switch (_id)
        {
            case RoomId.Apartment:
                for (int i = 0; i < 8; i++)
                {
                    float wx = 200f + i * 360f;
                    DrawRect(new Rect2(wx, GroundY - 260f, 60f, 80f), accentA);
                    DrawRect(new Rect2(wx + 4f, GroundY - 256f, 52f, 72f), SkyColor(_id) * 1.5f);
                    DrawRect(new Rect2(wx + 28f, GroundY - 256f, 4f, 72f), accentA);
                    DrawRect(new Rect2(wx + 4f,  GroundY - 224f, 52f, 4f), accentA);
                }
                break;

            case RoomId.Underneath:
                for (int i = 0; i < 20; i++)
                {
                    float sx = 80f + i * 150f;
                    float sh = 40f + (i % 4) * 20f;
                    DrawPolygon(new Vector2[] {
                        new Vector2(sx - 8f, 0f),
                        new Vector2(sx + 8f, 0f),
                        new Vector2(sx,      sh),
                    }, new Color[] { _groundColor, _groundColor, _groundColor * 0.7f });
                }
                for (int i = 0; i < 15; i++)
                {
                    float bx = 100f + i * 200f;
                    DrawRect(new Rect2(bx, GroundY - 18f, 30f, 18f), _groundColor * 1.3f);
                }
                break;

            case RoomId.Precinct6:
                for (int i = 0; i < 12; i++)
                {
                    float bx = 400f + i * 230f;
                    DrawRect(new Rect2(bx, GroundY - 200f, 8f, 200f), accentB);
                    DrawRect(new Rect2(bx - 40f, GroundY - 120f, 88f, 8f), accentB);
                }
                break;
        }
    }
}
