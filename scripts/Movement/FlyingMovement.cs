using Godot;

public partial class FlyingMovement : Node {
    [Export] public bool gravity_enabled = false;

    private CharacterBody2D body;

    public override void _Ready() {
        body = GetParent().GetParent<CharacterBody2D>();
    }
    public override void _PhysicsProcess(double delta) {
        if (gravity_enabled) {
            body.Velocity += body.GetGravity() * (float)delta;
        }

        body.MoveAndSlide();
    }

    public void SetVelocity(Vector2 direction, float value) {
        body.Velocity = direction.Normalized() * value;
    }
    public void AddVelocity(Vector2 direction, float value) {
        body.Velocity += direction.Normalized() * value;
    }
    public void Stop() {
        body.Velocity = Vector2.Zero;
    }
}
