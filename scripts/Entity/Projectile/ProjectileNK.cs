using System.Collections.Generic;
using Godot;

public partial class ProjectileNK : Projectile {
    [Export] public float damage = 0f;
    [Export] public float shield_damage = 5f;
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

    private void RemoveHitTile(TileMapLayer tileMap) {
        Vector2 localPosition = tileMap.ToLocal(hitbox.GlobalPosition);
        Vector2I centerTile = tileMap.LocalToMap(localPosition);

        Vector2I[] offsets = {
            Vector2I.Zero,
            Vector2I.Up,
            Vector2I.Down,
            Vector2I.Left,
            Vector2I.Right
        };

        foreach (Vector2I offset in offsets) {
            Vector2I tilePosition = centerTile + offset;

            if (tileMap.GetCellSourceId(tilePosition) == -1)
                continue;

            tileMap.EraseCell(tilePosition);
        }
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
            projectile.sprite.Play("Spawn");
        }
        public override void OnAnimationFinished() {
            projectile.state.ChangeState("Fly");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target && target.team != projectile.owner.team && !target.health.invincible) {
                projectile.state.ChangeState("Hit");
                if (target.type is CharacterType.InfectedCell) target.health.Damage(projectile.damage);
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Fly : LymphocyteTPJState {
        public Fly(ProjectileNK instance) : base(instance) {}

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
            if (FindCharacter(area) is Character target && target.team != projectile.owner.team && !target.health.invincible) {
                projectile.state.ChangeState("Hit");
                if (target.type is CharacterType.InfectedCell) target.health.Damage(projectile.damage);
            }
        }
        public override void OnPhysicsCollision(Node2D body) {
            if (body is not Character) {
                projectile.state.ChangeState("Hit");
            }
        }
    }
    private class Hit : LymphocyteTPJState {
        public Hit(ProjectileNK instance) : base(instance) {}

        public override void Enter() {
            projectile.sprite.Play("Hit");
            projectile.movement.Stop();
        }
        public override void OnAnimationFinished() {
            projectile.QueueFree();
        }
    }
}
