using System.Collections.Generic;
using Godot;

public partial class ProjectileMacrophage : Projectile {
    [Export] public float damage = 3f;
    [Export] public float speed = 200f;
    [Export] public float push_force = 100f;

    public new FlyingMovement movement;

    public override void _Ready() {
        initial_state = "Spawn";

        state = GetNode<StateMachine>("StateMachine");
		sprite = GetNode<AnimatedSprite2D>("Animator");
        movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
        hitbox = GetNode<Area2D>("Hitbox");

        sprite.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(state.OnAnimationFinished));
        hitbox.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        hitbox.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));

        var states = new Dictionary<string, State>() {
            {"Spawn", new Spawn(this)},
            {"Fly", new Fly(this)},
            {"Hit", new Hit(this)},
        };
        state.SetStates(initial_state, states);
    }

    private class MarophagePJState : State {
        public ProjectileMacrophage projectile;
        public MarophagePJState(ProjectileMacrophage instance) {
            projectile = instance;
        }
    }
    // States
    private class Spawn : MarophagePJState {
        public Spawn(ProjectileMacrophage instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Spawn");
            projectile.owner.Velocity = projectile.push_force / projectile.owner.weight * -projectile.aim.Normalized();
        }
        public override void OnAnimationFinished() {
            projectile.state.ChangeState("Fly");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target) {
                if (target.team != projectile.owner.team && !target.health.invincible) {
                    if (target.type is CharacterType.Fungi or CharacterType.BacteriaPlus or CharacterType.BacteriaMinus or CharacterType.VirusEnv or CharacterType.Virus) target.health.Damage(projectile.damage);
                    target.Velocity += projectile.push_force / target.weight * (target.GlobalPosition - projectile.GlobalPosition).Normalized();
                }
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Fly : MarophagePJState {
        public Fly(ProjectileMacrophage instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Fly");
            projectile.movement.SetVelocity(projectile.aim, projectile.speed);
        }
        public override void Exit() {
            projectile.movement.Stop();
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target) {
                if (target.team != projectile.owner.team && !target.health.invincible) {
                    if (target.type is CharacterType.Fungi or CharacterType.BacteriaPlus or CharacterType.BacteriaMinus or CharacterType.VirusEnv or CharacterType.Virus) target.health.Damage(projectile.damage);
                    target.Velocity += projectile.push_force / target.weight * (target.GlobalPosition - projectile.GlobalPosition).Normalized();
                }
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Hit : MarophagePJState {
        public Hit(ProjectileMacrophage instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Hit");
            projectile.movement.Stop();
            projectile.movement.gravity_enabled = true;
        }
        public override void OnAnimationFinished() {
            projectile.QueueFree();
        }
    }
}
