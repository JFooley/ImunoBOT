using System.Collections.Generic;
using Godot;

public partial class BacteriaMinus : Character {
	[Export] private float Impulse_strength = 150f;
	[Export] private float dash_range = 200f;
	[Export] private float rotation_speed = 3f;
 	[Export] private double MinimumManeuverDuration = 1.0;
	[Export] private double MaximumManeuverDuration = 2.0;

	[Export] private int damage = 3;
	[Export] private float push_force = 100f;

	public FlyingMovement movement;
	private double maneuver_timer;
	private Vector2 target_direction;

	public override void _Ready() {
		initial_state = "Idle";
		type = CharacterType.BacteriaMinus;
		team = CharacterTeam.Enemy;

		animator = GetNode<AnimationPlayer>("AnimationPlayer");
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		logic_collider = GetNode<Area2D>("AnimatedSprite2D/LogicCollider");
		physics_collider = GetNode<CollisionShape2D>("PhysicsCollider");
		state = GetNode<StateMachine>("StateMachine");
		movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
		health = GetNode<Health>("Behaviours/Health");
		health.Set(10, 10);

		health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
		animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
		logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));

		var states = new Dictionary<string, State>() {
			{"Idle", new Idle(this)},
			{"Hit", new Hit(this)},
			{"Die", new Die(this)}
		};
		state.SetStates(initial_state, states);
	}

	private void SetManeuver() {		
		Character player = RoomManager.player;

		if (player != null && GlobalPosition.DistanceTo(player.GlobalPosition) <= dash_range) {
			target_direction = GlobalPosition.DirectionTo(player.GlobalPosition);
		} else {
			target_direction = Vector2.FromAngle(Rotation + Mathf.Pi/2 * (float) GD.RandRange(-1d, 1d));
		}

		maneuver_timer = GD.RandRange(MinimumManeuverDuration, MaximumManeuverDuration);
	}
	private void ApplyImpulse() {
		movement.AddVelocity(Vector2.Right.Rotated(Rotation), Impulse_strength);
	}

	public class BacteriaMinusState : State {
		protected BacteriaMinus bacteria;
		public BacteriaMinusState(BacteriaMinus instance) {
			bacteria = instance;
		}

		public override void OnDamage() {
			if (bacteria.state.current_state is not Die) {
				bacteria.state.ChangeState(bacteria.health.dead ? "Die" : "Hit");
			}
		}
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target && target.team != bacteria.team) {
                target.health.Damage(bacteria.damage);
				target.Velocity += bacteria.push_force / target.weight * (target.GlobalPosition - bacteria.GlobalPosition + (target.GlobalPosition - bacteria.GlobalPosition)).Normalized();
            }
        }
	}
	public class Idle : BacteriaMinusState {
		public Idle(BacteriaMinus instance) : base(instance) {}

		public override void Enter() {
			bacteria.animator.Play("Idle");
			bacteria.SetManeuver();
		}
		public override void Update(double delta) {
			bacteria.movement.FrictionStop(factor: 0.1f, delta: delta);
			bacteria.Rotation = Mathf.RotateToward(bacteria.Rotation, bacteria.target_direction.Angle(), bacteria.rotation_speed * (float)delta);			

			bacteria.maneuver_timer -= delta;
			if (bacteria.maneuver_timer <= 0) {
				bacteria.ApplyImpulse();
				bacteria.SetManeuver();
			}
		}
	}
	public class Hit : BacteriaMinusState {
		public Hit(BacteriaMinus instance) : base(instance) {}

		public override void Enter() {
			bacteria.animator.Play("Hit");
		}
		public override void Update(double delta) {
			bacteria.movement.FrictionStop(factor: 0.1f, delta: delta);
			bacteria.Rotation = Mathf.RotateToward(bacteria.Rotation, bacteria.target_direction.Angle(), bacteria.rotation_speed * (float)delta);			
		}
		public override void OnAnimationFinished() {
			bacteria.state.ChangeState("Idle");
			bacteria.maneuver_timer = 0;
		}
	}
	public class Die : BacteriaMinusState {
		public Die(BacteriaMinus instance) : base(instance) {}

		public override void Enter() {
			bacteria.health.invincible = true;
			bacteria.animator.Play("Die");
		}
		public override void Update(double delta) {
			bacteria.movement.FrictionStop(factor: 0.1f, delta: delta);
		}
		public override void OnAnimationFinished() {
			bacteria.QueueFree();
		}
	}
}
