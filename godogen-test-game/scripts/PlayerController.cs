using Godot;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed = 200.0f;

    public override void _PhysicsProcess(double delta)
    {
        var direction = Vector2.Zero;
        if (Input.IsActionPressed("move_up"))    direction.Y -= 1;
        if (Input.IsActionPressed("move_down"))  direction.Y += 1;
        if (Input.IsActionPressed("move_left"))  direction.X -= 1;
        if (Input.IsActionPressed("move_right")) direction.X += 1;

        Velocity = direction.Normalized() * Speed;
        MoveAndSlide();
    }
}
