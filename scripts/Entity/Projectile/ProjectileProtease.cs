using System.Collections.Generic;
using Godot;

public partial class ProjectileProtease : Projectile {
    [Export] public float damage = 0f;
    [Export] public float shield_damage = 0f;
    [Export] public float speed = 500f;

    public override void _Ready() {
        initial_state = "Spawn";

        state = GetNode<StateMachine>("StateMachine");
		animator = GetNode<AnimatedSprite2D>("Animator");
        movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
        hitbox = GetNode<Area2D>("Hitbox");

        animator.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(state.OnAnimationFinished));
        hitbox.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));

        var states = new Dictionary<string, State>() {
            {"Spawn", new Spawn(this)},
            {"Fly", new Fly(this)},
        };
        state.SetStates(initial_state, states);
    }

    private class ProteasePJState : State {
        public ProjectileProtease projectile;
        public ProteasePJState(ProjectileProtease instance) {
            projectile = instance;
        }
    }

    // States
    private class Spawn : ProteasePJState {
        public Spawn(ProjectileProtease instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Spawn");
        }
        public override void OnAnimationFinished() {
            projectile.state.ChangeState("Fly");
        }
        public override void OnLogicCollision(Area2D area) {
            if (area.GetParent() is Projectile other_projectile) {
                if (other_projectile.owner != projectile.owner) {
                    return; 
                }
            }
        }
    }
    private class Fly : ProteasePJState {
        public Fly(ProjectileProtease instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Fly");
            projectile.movement.SetVelocity(projectile.aim, projectile.speed);
        }
        public override void OnLogicCollision(Area2D area) {
            if (area.GetParent() is Projectile other_projectile) {
                if (other_projectile.owner != projectile.owner) {
                    return; 
                }
            }
        }
    }
}
