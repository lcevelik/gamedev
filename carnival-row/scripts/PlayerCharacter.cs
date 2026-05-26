using Godot;

public partial class PlayerCharacter : CharacterBody2D
{
    private const float Gravity   = 900f;
    private const float WalkSpeed = 150f;
    private const float JumpForce = -380f;

    private CharacterSprite _sprite = null!;
    public Camera2D Camera { get; private set; } = null!;

    public bool         DialogueLocked { get; set; }
    public NpcCharacter? NearbyNpc     { get; set; }

    private Label _attackPrompt = null!;
    private float _attackTimer;
    private bool  _facingRight = true;

    public override void _Ready()
    {
        EnsureAction("ui_jump",    Key.W, Key.Space, Key.Up);
        EnsureAction("ui_attack",  Key.Q);
        EnsureAction("ui_interact", Key.E, Key.F);
        AddKeyToAction("ui_left",  Key.A);
        AddKeyToAction("ui_right", Key.D);

        // Collision capsule: feet at y=0, top at y=-40
        var col = new CollisionShape2D();
        var cap = new CapsuleShape2D { Radius = 12f, Height = 40f };
        col.Shape    = cap;
        col.Position = new Vector2(0f, -20f);
        AddChild(col);

        _sprite = new CharacterSprite(CharacterSprite.SpriteType.Heroine);
        AddChild(_sprite);

        Camera = new Camera2D
        {
            PositionSmoothingEnabled = true,
            PositionSmoothingSpeed   = 6f,
            Zoom        = new Vector2(3f, 3f),
            LimitLeft   = 0,
            LimitRight  = 3000,
            LimitTop    = -200,
            LimitBottom = 600,
        };
        AddChild(Camera);

        _attackPrompt = new Label();
        _attackPrompt.Text = "⚔ [Q] Attack";
        _attackPrompt.AddThemeColorOverride("font_color", new Color(1f, 0.35f, 0.2f));
        _attackPrompt.AddThemeFontSizeOverride("font_size", 9);
        _attackPrompt.Position = new Vector2(-40f, -60f);
        _attackPrompt.Visible  = false;
        AddChild(_attackPrompt);

        CollisionLayer = 1;
        CollisionMask  = 1 | 2; // world + enemies
        UpDirection    = Vector2.Up;
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt  = (float)delta;
        var   vel = Velocity;

        // Gravity
        if (!IsOnFloor())
            vel.Y += Gravity * dt;

        if (DialogueLocked)
        {
            vel.X = 0f;
            Velocity = vel;
            _sprite.SetAnimation("idle");
            MoveAndSlide();
            return;
        }

        // Attack lock-out
        if (_attackTimer > 0f)
        {
            _attackTimer -= dt;
            vel.X         = 0f;
            Velocity      = vel;
            MoveAndSlide();
            return;
        }

        // Jump
        if (Input.IsActionJustPressed("ui_jump") && IsOnFloor())
        {
            vel.Y = JumpForce;
            _sprite.SetAnimation("jump");
        }

        // Attack
        if (Input.IsActionJustPressed("ui_attack") && IsOnFloor())
        {
            _attackTimer = 0.45f;
            _sprite.SetAnimation("attack");
            CombatManager.Instance?.TryAttack();
            vel.X    = 0f;
            Velocity = vel;
            MoveAndSlide();
            return;
        }

        // Horizontal movement
        float dir = 0f;
        if (Input.IsActionPressed("ui_right")) dir += 1f;
        if (Input.IsActionPressed("ui_left"))  dir -= 1f;

        vel.X = dir * WalkSpeed;

        if (dir != 0f)
        {
            _facingRight = dir > 0f;
            _sprite.SetFacingRight(_facingRight);
        }

        // Animation state
        if (!IsOnFloor())
            _sprite.SetAnimation("jump");
        else if (Mathf.Abs(vel.X) > 5f)
            _sprite.SetAnimation("run");
        else
            _sprite.SetAnimation("idle");

        _attackPrompt.Visible = CombatManager.Instance?.NearestEnemy != null && !DialogueLocked;

        Velocity = vel;
        MoveAndSlide();
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (DialogueLocked) return;

        if (@event.IsActionPressed("ui_interact")
            && NearbyNpc != null
            && !string.IsNullOrEmpty(NearbyNpc.DialogueId))
        {
            NearbyNpc.TriggerDialogue();
            GetViewport().SetInputAsHandled();
        }
    }

    private static void EnsureAction(string action, params Key[] keys)
    {
        if (!InputMap.HasAction(action)) InputMap.AddAction(action);
        foreach (var key in keys) AddKeyToAction(action, key);
    }

    private static void AddKeyToAction(string action, Key key)
    {
        if (!InputMap.HasAction(action)) InputMap.AddAction(action);
        foreach (var e in InputMap.ActionGetEvents(action))
            if (e is InputEventKey k && k.PhysicalKeycode == key) return;
        var ev = new InputEventKey { PhysicalKeycode = key };
        InputMap.ActionAddEvent(action, ev);
    }
}
