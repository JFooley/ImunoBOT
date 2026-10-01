using System.Collections.Generic;
using Godot;

public partial class ProjectileNK : Projectile {
    [Export] public float damage = 0f;
    [Export] public float shield_damage = 5f;
    [Export] public float speed = 100f;
    [Export] public float acceleration = 1000f;

    public override void _Ready() {
        initial_state = "Spawn";

        state = GetNode<StateMachine>("StateMachine");
		animator = GetNode<AnimatedSprite2D>("Animator");
        movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
        hitbox = GetNode<Area2D>("Hitbox");

        animator.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(state.OnAnimationFinished));
        hitbox.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        hitbox.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnBodyCollision));

        var states = new Dictionary<string, State>() {
            {"Spawn", new Spawn(this)},
            {"Fly", new Fly(this)},
            {"Hit", new Hit(this)},
        };
        state.SetStates(initial_state, states);
    }

    private class LymphocyteTPJState : State {
        public ProjectileNK projectile;
        public LymphocyteTPJState(ProjectileNK instance) {
            projectile = instance;
        }
    }

    // States
    private class Spawn : LymphocyteTPJState {
        public Spawn(ProjectileNK instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Spawn");
        }
        public override void OnAnimationFinished() {
            projectile.state.ChangeState("Fly");
        }
        public override void OnLogicCollision(Area2D area) {
            if (area.GetParent() is Projectile other_projectile) {
                if (other_projectile.owner != projectile.owner) {
                    projectile.state.ChangeState("Hit"); 
                }
            } else if (area.GetParent() is Character character) {
                if (character != projectile.owner) {
                    projectile.state.ChangeState("Hit"); 
                }
            }
        }
        public override void OnTileCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Fly : LymphocyteTPJState {
        public Fly(ProjectileNK instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Fly");
            projectile.movement.SetSpeed(projectile.aim, projectile.speed);
        }
        public override void Update(double delta) {
            projectile.movement.SetAcceleration(projectile.aim, projectile.acceleration * (float) delta);
        }
        public override void Exit() {
            projectile.movement.Stop();
        }
        public override void OnLogicCollision(Area2D area) {
            if (area.GetParent() is Projectile other_projectile) {
                if (other_projectile.owner != projectile.owner) {
                    projectile.state.ChangeState("Hit"); 
                }
            } else if (area.GetParent() is Character character) {
                if (character != projectile.owner) {
                    projectile.state.ChangeState("Hit"); 
                }
            }
        }
        public override void OnTileCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Hit : LymphocyteTPJState {
        public Hit(ProjectileNK instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Hit");
            projectile.movement.Stop();
        }
        public override void OnAnimationFinished() {
            projectile.QueueFree();
        }
    }
}
