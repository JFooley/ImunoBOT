using System.Collections.Generic;
using Godot;

public partial class ProjectileT : Projectile {
    [Export] public int damage = 1;
    [Export] public float speed = 100f;
    [Export] public float acceleration = 1000f;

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

    private class LymphocyteTState : State {
        public ProjectileT projectile;
        public LymphocyteTState(ProjectileT instance) {
            projectile = instance;
        }
    }

    // States
    private class Spawn : LymphocyteTState {
        public Spawn(ProjectileT instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Spawn");
        }
        public override void OnAnimationFinished() {
            projectile.state.ChangeState("Fly");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target && target.team != projectile.owner.team) {
                projectile.state.ChangeState("Hit");
                if (target.type is CharacterType.Fungi or CharacterType.BacteriaPlus or CharacterType.BacteriaMinus or CharacterType.VirusEnv or CharacterType.Virus) {
                    target.health.Damage(projectile.damage);
                }
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Fly : LymphocyteTState {
        public Fly(ProjectileT instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Fly");
            projectile.movement.SetVelocity(projectile.aim, projectile.speed);
        }
        public override void Update(double delta) {
            projectile.movement.AddVelocity(projectile.aim, projectile.acceleration * (float) delta);
        }
        public override void Exit() {
            projectile.movement.Stop();
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target && target.team != projectile.owner.team) {
                projectile.state.ChangeState("Hit");
                if (target.type is CharacterType.Fungi or CharacterType.BacteriaPlus or CharacterType.BacteriaMinus or CharacterType.VirusEnv or CharacterType.Virus) {
                    target.health.Damage(projectile.damage);
                }
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Hit : LymphocyteTState {
        public Hit(ProjectileT instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Hit");
            projectile.movement.Stop();
        }
        public override void OnAnimationFinished() {
            projectile.QueueFree();
        }
    }
}
