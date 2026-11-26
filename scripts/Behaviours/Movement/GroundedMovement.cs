using Godot;

public partial class GroundedMovement : Movement {
    [Export] public float speed = 140;
    [Export] public float vertical_jump_speed = 400f;
    [Export] public float horizontal_jump_speed = 200f;
    [Export] public float air_terminal_speed = 430f;
    [Export] public bool gravity = true;
    [Export] public float gravity_scaling = 1f;
    
    [Export] public Vector2 last_safe_position;

    public bool was_on_floor;
    [Signal] public delegate void OnGroundEventHandler();

    public override void _Ready() {
        body = GetParent().GetParent<CharacterBody2D>();
    }
    public override void _PhysicsProcess(double delta) {
        was_on_floor = body.IsOnFloor();

        if (!body.IsOnFloor()) {
            if (gravity) {
                body.Velocity += body.GetGravity() * (float) delta * gravity_scaling;
            }

            if (body.Velocity.Length() > this.air_terminal_speed) {
                body.Velocity = body.Velocity.Normalized() * this.air_terminal_speed;
            }
        }

        body.MoveAndSlide();

        if (!was_on_floor && body.IsOnFloor()) {
            EmitSignal(SignalName.OnGround);
        } else if (was_on_floor && !body.IsOnFloor() && body.Velocity == Vector2.Zero) {
            last_safe_position = body.GlobalPosition;
        }

    }

    public void Move(float direction = 1) {
        body.Velocity = new Vector2(this.speed * direction, body.Velocity.Y);
    }
    public void Stop(bool all = false) {
        body.Velocity = all ? new Vector2(0, 0) : new Vector2(0, body.Velocity.Y);
    }
    public void FrictionStop(float factor = 0.1f, double delta = 1) {
        body.Velocity = new Vector2(body.Velocity.X * Mathf.Pow(factor, (float) delta), body.Velocity.Y);
    }
    public void Jump(bool force = false, bool constant = false) {
        if (body.IsOnFloor() || force) {
            if (constant) {
                body.Velocity = new Vector2(body.Velocity.X, -this.vertical_jump_speed);
            } else {
                body.Velocity += new Vector2(0, -this.vertical_jump_speed);
            }
        }
    }
    public void ForwardJump(float facing = 1, bool force = false) {
        if (body.IsOnWallOnly() || force) {
            body.Velocity = new Vector2(horizontal_jump_speed * facing, -this.vertical_jump_speed*0.75f); // 45°
        }
    }
    public void CutJump() {
        if (body.Velocity.Y < 0) {
            body.Velocity = new Vector2(body.Velocity.X, 0);
        }
    }
}
