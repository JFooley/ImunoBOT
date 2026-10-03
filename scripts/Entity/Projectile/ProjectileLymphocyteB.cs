using System.Collections.Generic;
using Godot;

public partial class ProjectileLymphocyteB : Projectile {
    [Export] public float damage = 0f;
    [Export] public float shield_damage = 1f;
    [Export] public float speed = 300f;
    public Character target;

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
            {"Hit", new Hit(this)},
        };
        state.SetStates(initial_state, states);
    }

    public override void SetAim(Vector2 aim) {
        this.aim = aim;
        this.Rotation = new Vector2(GD.RandRange(-1, 1), GD.RandRange(-1, 1)).Angle();
    }
    public void UpdateAngle() {
        this.Rotation = Mathf.LerpAngle(this.Rotation, this.aim.Angle(), 0.1f);
        this.Velocity = this.Velocity.Length() * Vector2.FromAngle(this.Rotation);
    }

    private class LymphocyteBPJState : State {
        public ProjectileLymphocyteB projectile;
        public LymphocyteBPJState(ProjectileLymphocyteB instance) {
            projectile = instance;
        }
    }

    // States
    private class Spawn : LymphocyteBPJState {
        public Spawn(ProjectileLymphocyteB instance) : base(instance) {}

        public override void Enter() {
            projectile.animator.Play("Alt" + GD.RandRange(1, 4));
        }
        public override void Update(double delta) {
            projectile.UpdateAngle();
            projectile.movement.SetVelocity(Vector2.FromAngle(projectile.Rotation), projectile.speed);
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
    private class Fly : LymphocyteBPJState {
        public Fly(ProjectileLymphocyteB instance) : base(instance) {}

        public override void Enter() {
            projectile.movement.SetVelocity(Vector2.FromAngle(projectile.Rotation), projectile.speed);
        }
        public override void Update(double delta) {
            projectile.UpdateAngle();
            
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
    private class Hit : LymphocyteBPJState {
        public Hit(ProjectileLymphocyteB instance) : base(instance) {}

        public override void Enter() {
            projectile.movement.Stop();
        }
    }
}
