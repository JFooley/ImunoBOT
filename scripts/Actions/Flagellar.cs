using Godot;

public partial class Flagellar : Action {
    [Export] public AnimatedSprite2D animator;
    [Export] public CpuParticles2D particles;
    [Export] public Vector2 position_offset;
    [Export] public float speed = 200f;
    [Export] public double max_fly_time;
    private double fly_time;
    private ImunoBot player;
    private Vector2 direction;

    public override void _Ready() {
        animator.Animation = "Off";
        animator.Frame = animator.SpriteFrames.GetFrameCount("Off") - 1;
        particles.Emitting = false;
        
        player = GetParent().GetParent<ImunoBot>();
        animator.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(OnAnimationFinished));
    }
    public override void _Process(double delta) {
        this.TurnOnAndOff();

        if (animator.Animation == "Running") {
            fly_time -= delta;
            if (player.state.current_state is ImunoBot.Dash) player.Velocity = direction.Normalized() * speed;

            if (fly_time <= 0 || player.state.current_state is ImunoBot.Hit) {
                animator.Play("Cooldown");
                animator.RotationDegrees = 0;
                particles.Emitting = false;

                if (player.state.current_state is ImunoBot.Dash) player.state.current_state.Finish();
            }
        } else {
            this.RechargeResource(delta);
            animator.Scale = player.sprite.Scale;

            if (animator.Animation == "Cooldown" && this.current_resource >= this.max_resource) {
                animator.Play("Idle");
            }
        } 

        this.GlobalPosition = this.GlobalPosition.Lerp(player.GlobalPosition + (position_offset * player.sprite.Scale), 0.4f);
    }

    public void OnAnimationFinished() {
        switch (animator.Animation) {
            case "On":
                animator.Play("Idle");
                break;
        }
    }
    public void TurnOnAndOff() {
        if (player.state.current_state is ImunoBot.Idle && this.animator.Animation == "Off") {
            this.animator.Play("On");
        } else if (player.state.current_state is ImunoBot.Death && this.animator.Animation != "Off") {
            this.animator.Play("Off");
        }
    }

    public override void Passive(Character owner, Vector2 aim, Vector2 position) {
        if (Input.IsActionJustPressed("Dash") && player.state.current_state.free) {
            OnActivation(owner, aim, position);
        }
    }
    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (animator.Animation == "Idle" && UseIfAvaliable()) {
            direction = aim;
            fly_time = max_fly_time;

            animator.Play("Running");
            animator.Rotation = direction.Angle() + (Mathf.Pi/4 * animator.Scale.X) + (player.sprite.Scale.X < 0 ? Mathf.Pi : 0);
            particles.Emitting = true;

            player.UpdateFacing();
            player.state.ChangeState("Dash");
        }
    }
}