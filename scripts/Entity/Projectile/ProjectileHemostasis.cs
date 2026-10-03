using System.Collections.Generic;
using Godot;

public partial class ProjectileHemostasis : Projectile {
    [Export] public float damage = 1f;
    [Export] public float shield_damage = 0f;
    [Export] public float speed = 150f;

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
        };
        state.SetStates(initial_state, states);
    }

    private class HemostasisPJState : State {
        public ProjectileHemostasis projectile;
        public HemostasisPJState(ProjectileHemostasis instance) {
            projectile = instance;
        }
    }

    // States
    private class Spawn : HemostasisPJState {
        public Spawn(ProjectileHemostasis instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Alt" + GD.RandRange(1, 4));
        }
        public override void Update(double delta) {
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
    private class Fly : HemostasisPJState {
        public Fly(ProjectileHemostasis instance) : base(instance) {}

        public override void Enter() {
            projectile.movement.SetVelocity(projectile.aim, projectile.speed);
            projectile.movement.gravity_enabled = true;
        }
        public override void OnLogicCollision(Area2D area) {
            if (area.GetParent() is Projectile other_projectile) {
                if (other_projectile.owner != projectile.owner) {
                    projectile.QueueFree(); 
                }
            } else if (area.GetParent() is Character character) {
                if (character != projectile.owner) {
                    projectile.QueueFree(); 
                }
            }
        }
        public override void OnTileCollision(Node2D body) {
            if (body is not Character) {
                projectile.QueueFree();
            }
        }
    }
}
