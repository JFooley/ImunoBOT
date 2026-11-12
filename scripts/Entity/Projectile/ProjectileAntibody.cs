using System.Collections.Generic;
using Godot;

public partial class ProjectileAntibody : Projectile {
    [Export] public float speed = 300f;
    public Character target;

    public new FlyingMovement movement;

    public override void _Ready() {
        initial_state = "Fly";

        type = CharacterType.Projectile;

        state = GetNode<StateMachine>("StateMachine");
		sprite = GetNode<AnimatedSprite2D>("Animator");
        movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
        hitbox = GetNode<Area2D>("Hitbox");

        sprite.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(state.OnAnimationFinished));
        hitbox.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));

        var states = new Dictionary<string, State>() {
            {"Fly", new Fly(this)},
            {"Hit", new Hit(this)},
            {"Fade", new Fade(this)}
        };
        state.SetStates(initial_state, states);
    }

    public void UpdateAngle(double delta) {
        this.Rotation = Mathf.LerpAngle(this.Rotation, this.aim.Angle(), 1f - Mathf.Exp(-5 * (float) delta));
        this.SetAimRotation(this, Vector2.FromAngle(this.Rotation));
        this.Velocity = this.Velocity.Length() * Vector2.FromAngle(this.Rotation);
    }

    private class AntibodyPJState : State {
        public ProjectileAntibody projectile;
        public AntibodyPJState(ProjectileAntibody instance) {
            projectile = instance;
        }
    }
    // States
    private class Fly : AntibodyPJState {
        public Fly(ProjectileAntibody instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Alt" + GD.RandRange(1, 4));
            projectile.movement.SetVelocity(Vector2.FromAngle(projectile.Rotation), projectile.speed);
        }
        public override void Update(double delta) {
            projectile.UpdateAngle(delta);
        }
        public override void Exit() {
            projectile.movement.Stop();
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target && target.team != projectile.owner.team  && !target.health.invincible) {
                if (target.type is CharacterType.Fungi or CharacterType.BacteriaPlus or CharacterType.BacteriaMinus or CharacterType.VirusEnv or CharacterType.Virus or CharacterType.Parasite) {
                    projectile.target = target;
                    projectile.CallDeferred(Node.MethodName.Reparent, target);
                    projectile.state.ChangeState("Hit");
                }
            }
        }
    }
    private class Hit : AntibodyPJState {
        public Hit(ProjectileAntibody instance) : base(instance) {}

        public override void Enter() {
            projectile.movement.Stop();
            projectile.target.health.damage_scale = Antibody.GetAntigenCount(projectile.target.type);
            projectile.target.health.Connect(Health.SignalName.Damaged, Callable.From(Finish));
        }
        public override void Finish() {
            projectile.target.health.damage_scale = 1f;
            projectile.target.health.Disconnect(Health.SignalName.Damaged, Callable.From(Finish));
            projectile.state.ChangeState("Fade");
        }
    }
    private class Fade : AntibodyPJState {
        public Fade(ProjectileAntibody instance) : base(instance) {}

        public override void Update(double delta) {
            if (projectile.sprite.Modulate == Colors.Transparent) {
                Finish();
            } else {
                projectile.sprite.Modulate = new Color(1, 1, 1, Mathf.Max(0, projectile.sprite.Modulate.A - 2 * (float) delta));
            }
        }
        public override void Exit() {
            projectile.QueueFree();
        }
        public override void Finish() {
            projectile.state.ClearState();
        }
    }
}
