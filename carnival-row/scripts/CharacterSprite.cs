using Godot;

/// Character visual — fully procedural shapes, no asset files.
/// All three modes (Npc, Heroine, Knight) draw with _Draw().
public partial class CharacterSprite : Node2D
{
    // ── Backward-compat NPC API ───────────────────────────────────────
    public enum Race { Human, Pix, Trow }
    public enum Dir  { Down, Up, Left, Right }

    public Race  CharacterRace = Race.Human;
    public Color SkinColor  = new Color(0.83f, 0.59f, 0.42f);
    public Color HairColor  = new Color(0.36f, 0.20f, 0.09f);
    public Color ClothColor = new Color(0.55f, 0.37f, 0.24f);
    public Color LegColor   = new Color(0.24f, 0.15f, 0.08f);
    public Dir   Facing     = Dir.Down;

    public void SetMoving(bool v)
    {
        if (_moving == v) return;
        _moving = v;
        if (!v && IsInsideTree()) QueueRedraw();
    }

    // ── Spritesheet-mode stub (API kept for callers) ──────────────────
    public enum SpriteType { Npc, Heroine, Knight }
    public AnimatedSprite2D? Inner => null; // no longer used

    private readonly SpriteType _type;
    private bool   _moving;
    private bool   _facingRight = true;
    private string _animName    = "idle";
    private float  _walk;
    private float  _time;

    public CharacterSprite() : this(SpriteType.Npc) { }
    public CharacterSprite(SpriteType type) => _type = type;

    public void SetAnimation(string anim)
    {
        if (_animName == anim) return;
        _animName = anim;
        if (IsInsideTree()) QueueRedraw();
    }

    public void SetFacingRight(bool right)
    {
        if (_facingRight == right) return;
        _facingRight = right;
        if (IsInsideTree()) QueueRedraw();
    }

    // ── Process: animate walk cycle ───────────────────────────────────
    public override void _Process(double delta)
    {
        _time += (float)delta;
        bool animated = _moving || _animName == "run" || CharacterRace == Race.Pix;
        if (!animated) return;
        if (_moving || _animName == "run") _walk += (float)delta * 8f;
        if (IsInsideTree()) QueueRedraw();
    }

    // ── Draw dispatcher ───────────────────────────────────────────────
    public override void _Draw()
    {
        switch (_type)
        {
            case SpriteType.Heroine: DrawHeroine(); break;
            case SpriteType.Knight:  DrawKnight();  break;
            default:                 DrawNpc();     break;
        }
    }

    // ── Heroine (player) — slim blue figure ───────────────────────────
    private void DrawHeroine()
    {
        float flip   = _facingRight ? 1f : -1f;
        bool  moving = _animName == "run";
        bool  inAir  = _animName == "jump";
        bool  attack = _animName == "attack";

        float bob  = moving ? Mathf.Sin(_walk) * 2f : 0f;
        float legA = moving ? Mathf.Sin(_walk) * 6f : (inAir ? -8f : 0f);
        float legB = moving ? -legA                 : (inAir ?  4f : 0f);

        var bodyCol = attack ? new Color(0.90f, 0.35f, 0.20f) : new Color(0.25f, 0.38f, 0.72f);
        var legCol  = new Color(0.16f, 0.16f, 0.32f);
        var skinCol = new Color(0.88f, 0.70f, 0.54f);
        var hairCol = new Color(0.22f, 0.15f, 0.08f);

        // Legs
        DrawRect(new Rect2(-6f,  -20f + legA,  5f, 20f), legCol);
        DrawRect(new Rect2( 1f,  -20f + legB,  5f, 20f), legCol);

        // Body
        DrawRect(new Rect2(-7f, -(20f + 18f) + bob, 14f, 18f), bodyCol);

        // Attack arm extension
        if (attack)
            DrawRect(new Rect2(flip > 0 ? 7f : -13f, -(20f + 14f) + bob, 14f, 5f), bodyCol);

        // Head
        float headY = -(20f + 18f + 8f) + bob;
        DrawCircle(new Vector2(0f, headY), 8f, hairCol);
        DrawCircle(new Vector2(0f, headY), 7f, skinCol);

        // Eyes
        float eyeX = flip * 3f;
        DrawCircle(new Vector2(eyeX - 2f, headY - 1f), 1.5f, new Color(0.1f, 0.08f, 0.05f));
        DrawCircle(new Vector2(eyeX + 2f, headY - 1f), 1.5f, new Color(0.1f, 0.08f, 0.05f));
    }

    // ── Knight (enemy) — stocky armored figure in dark grey ──────────
    private void DrawKnight()
    {
        float flip   = _facingRight ? 1f : -1f;
        bool  moving = _animName == "run";
        bool  inAir  = _animName == "jump";
        bool  attack = _animName == "attack";
        bool  hurt   = _animName == "hurt";

        float bob  = moving ? Mathf.Sin(_walk) * 2f  : 0f;
        float legA = moving ? Mathf.Sin(_walk) * 5f  : (inAir ? -6f : 0f);
        float legB = moving ? -legA                  : (inAir ?  3f : 0f);

        var armorCol = hurt ? new Color(0.85f, 0.25f, 0.20f)
                            : new Color(0.30f, 0.30f, 0.35f);
        var darkCol  = new Color(0.16f, 0.14f, 0.16f);
        var accentCol= new Color(0.55f, 0.42f, 0.18f); // gold trim

        // Greaves
        DrawRect(new Rect2(-9f,  -22f + legA, 8f, 22f), armorCol);
        DrawRect(new Rect2( 1f,  -22f + legB, 8f, 22f), armorCol);

        // Torso plate
        DrawRect(new Rect2(-10f, -(22f + 22f) + bob, 20f, 22f), armorCol);
        // Gold chest trim
        DrawRect(new Rect2(-10f, -(22f + 22f) + bob,  20f, 2f), accentCol);
        DrawRect(new Rect2(-10f, -(22f +  2f) + bob,  20f, 2f), accentCol);

        // Sword arm extension
        if (attack)
        {
            float ax = flip > 0 ? 10f : -26f;
            DrawRect(new Rect2(ax, -(22f + 18f) + bob, 20f, 4f), accentCol);
            DrawRect(new Rect2(ax + (flip > 0 ? 18f : 0f), -(22f + 22f) + bob, 4f, 22f), accentCol);
        }

        // Helmet
        float hy = -(22f + 22f + 12f) + bob;
        DrawRect(new Rect2(-10f, hy - 4f, 20f, 4f), darkCol); // visor top
        DrawCircle(new Vector2(0f, hy), 10f, armorCol);
        DrawRect(new Rect2(-6f, hy - 2f, 12f, 7f), darkCol); // visor slot
        // Gold helmet trim
        DrawRect(new Rect2(-10f, hy - 4f, 20f, 2f), accentCol);
    }

    // ── NPC procedural drawing ─────────────────────────────────────────
    private void DrawNpc()
    {
        float bob  = _moving ? Mathf.Sin(_walk) * 1.5f : 0f;
        float legA = _moving ? Mathf.Sin(_walk) * 4f   : 0f;
        float legB = -legA;

        float bodyW = CharacterRace == Race.Trow ? 22f : 16f;
        float bodyH = CharacterRace == Race.Trow ? 18f : 15f;
        float headR = CharacterRace == Race.Trow ? 11f : 8f;
        float legW  = CharacterRace == Race.Trow ? 8f  : 6f;
        var   shoe  = LegColor * 0.55f;

        DrawRect(new Rect2(-legW - 1f, -16f + legA, legW, 16f), LegColor);
        DrawRect(new Rect2(1f,          -16f + legB, legW, 16f), LegColor);
        DrawRect(new Rect2(-legW - 2f,  -1f + legA, legW + 2f, 3f), shoe);
        DrawRect(new Rect2(0f,           -1f + legB, legW + 2f, 3f), shoe);

        DrawRect(new Rect2(-bodyW * 0.5f, -(16f + bodyH) + bob, bodyW, bodyH), ClothColor);

        float headY = -(16f + bodyH + headR * 0.9f) + bob;
        DrawCircle(new Vector2(0f, headY), headR,      HairColor);
        DrawCircle(new Vector2(0f, headY), headR - 1f, SkinColor);

        if (Facing != Dir.Up)
        {
            var eye = new Color(0.08f, 0.04f, 0.02f);
            DrawCircle(new Vector2(-3f, headY - 1f), 1.5f, eye);
            DrawCircle(new Vector2( 3f, headY - 1f), 1.5f, eye);
        }

        if (CharacterRace == Race.Pix)
        {
            float h  = (_time * 0.06f) % 1.0f;
            var   wc = new Color(0.28f + h * 0.4f, 0.72f, 0.90f, 0.44f);
            DrawRect(new Rect2(-24f, -(16f + bodyH + 10f) + bob, 14f, 14f), wc);
            DrawRect(new Rect2( 10f, -(16f + bodyH + 10f) + bob, 14f, 14f), wc);
        }
    }
}
