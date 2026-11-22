using Godot;

public partial class FlyingMovement : Movement {
    [Export] public bool gravity_enabled = false;
    public float gravity_scaling = 1f;

    public override void _Ready() {
        body = GetParent().GetParent<CharacterBody2D>();
    }
    public override void _PhysicsProcess(double delta) {
        if (gravity_enabled) {
            body.Velocity += body.GetGravity() * (float)delta * gravity_scaling;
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
    public void FrictionStop(float factor = 0.1f, double delta = 1) {
        body.Velocity = body.Velocity * Mathf.Pow(factor, (float) delta);
    }
}
