using System.Collections.Generic;
using Godot;

public partial class Dummy : Character {
    public FlyingMovement movement;

    public override void _Ready() {
        initial_state = "Idle";

        type = CharacterType.BacteriaMinus;
        team = CharacterTeam.Enemy;
        
		animator = GetNode<AnimationPlayer>("AnimationPlayer");
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        logic_collider = GetNode<Area2D>("AnimatedSprite2D/LogicCollider");

        state = GetNode<StateMachine>("StateMachine");

        movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
        health = GetNode<Health>("Behaviours/Health");

        health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
        animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
        
        logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        logic_collider.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));

        var states = new Dictionary<string, State>() {
            {"Idle", new Idle(this)},
            {"Hit", new Hit(this)}
        };
        state.SetStates(initial_state, states);
    }

    public void UpdateFacing() {
        if (this.aim.X != 0 && this.aim.X != this.sprite.Scale.X) {
            this.sprite.Scale = new Vector2(Mathf.Sign(this.aim.X), 1);
        }
    }
    public void InvertFacing() {
        this.sprite.Scale = new Vector2(-this.sprite.Scale.X, 1);
    }
    public void Move() {
        movement.AddVelocity(new Vector2(GD.RandRange(-1, 1), GD.RandRange(-1, 1)), GD.RandRange(-100, 100));
    }
    public void Brake(double delta) {
        movement.FrictionStop(factor: 0.1f, delta: delta);
    }

    public class DummyState : State {
        public Dummy character;
        public DummyState(Dummy instance) {
            character = instance;
        }
    }
    // States
    public class Idle : DummyState {
        public Idle(Dummy instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Idle");
        }
        public override void Update(double delta) {
            character.Brake(delta);
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
    }
    public class Hit : DummyState {
        public Hit(Dummy instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            character.animator.Play("Hit");
            character.health.invincible = true;
        }
        public override void Update(double delta) {
            character.Brake(delta);
        }
        public override void Exit() {
            character.health.invincible = false;
            character.health.Reset();
        }
        public override void OnAnimationFinished() {
            character.state.ChangeState("Idle");
        }
    }

}