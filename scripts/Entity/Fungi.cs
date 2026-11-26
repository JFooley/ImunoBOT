using Godot;
using System.Collections.Generic;

public partial class Fungi : Character {
	private static string FungiScenePath = "res://scenes/entity/fungi.tscn";
	private static double minimum_spawn_time = 1.0;
	private static double minimum_lifetime = 5.0;
	private static double maximum_lifetime = 10.0;
	private static int fungi_count = 0;
	private static int max_fungi_count = 10;

	private GroundedMovement movement;
	private Node2D SpawnRoot;

	private string variation = "A";
	[Export] private int damage = 1;
	[Export] private float push_force = 100f;
	[Export] private float spore_speed = 50f;
	private double lifetime;
	private double reproduction_delay;

	private bool start_as_spore;
	[Export] private bool source;

	public override void _Ready() {
		initial_state = start_as_spore ? "Spore" : "Spawn";

		type = CharacterType.Fungi;
		team = CharacterTeam.Enemy;

		animator = GetNode<AnimationPlayer>("AnimationPlayer");
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		movement = GetNode<GroundedMovement>("Behaviours/MovementGrounded");
		SpawnRoot = GetNode<Node2D>("SpawnRoot");
		

		logic_collider = GetNode<Area2D>("AnimatedSprite2D/LogicCollider");
		state = GetNode<StateMachine>("StateMachine");
		health = GetNode<Health>("Behaviours/Health");

		health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
		animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
		logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
		logic_collider.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));
		movement.Connect(GroundedMovement.SignalName.OnGround, Callable.From(state.OnGround));

		var states = new Dictionary<string, State>() {
			{"Idle", new Idle(this)},
			{"Spore", new Spore(this)},
			{"Spawn", new Spawn(this)},
			{"Attack", new Attack(this)},
			{"Hit", new Hit(this)},
			{"Die", new Die(this)}
		};
		state.SetStates(initial_state, states);

		lifetime = GD.RandRange(minimum_lifetime, maximum_lifetime);
		reproduction_delay = GD.RandRange(minimum_spawn_time, lifetime);

		fungi_count += 1;
	}

	private void RandomizeAppearance() {
		variation = GD.Randf() < 0.5f ? "A" : "B";
		Scale = new Vector2(GD.Randf() < 0.5f ? -1 : 1, Scale.Y);
	}
	private void SpawnSpore() {
		PackedScene new_fungi = GD.Load<PackedScene>(FungiScenePath);
		SceneManager.InstantiateEntity<Fungi>(new_fungi, spore => {
			spore.start_as_spore = true;
			spore.GlobalPosition = SpawnRoot.GlobalPosition;
			float angle = (float) GD.RandRange(Mathf.Pi, Mathf.Pi * 2f);
			spore.Velocity = spore_speed * Mathf.Sqrt(2f) * Vector2.FromAngle(angle);
		});
	}

	public class FungiState : State {
		protected readonly Fungi fungi;
		public FungiState(Fungi instance) {
			fungi = instance;
		}

        public override void Update(double delta) {
            fungi.movement.Stop(true);
        }
		public override void OnDamage() {
			fungi.state.ChangeState(fungi.health.dead ? "Die" : "Hit");
		}
		public override void OnLogicCollision(Area2D area) {
			if (fungi.state.current_state is Die) return;
            if (FindCharacter(area) is Character target && target.team != fungi.team) {
                target.health.Damage(fungi.damage);
				target.Velocity += fungi.push_force / target.weight * (target.GlobalPosition - fungi.GlobalPosition + (target.GlobalPosition - fungi.GlobalPosition)).Normalized();
            }
        }
	}
	public class Idle : FungiState {
		public Idle(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.animator.Play("Idle" + fungi.variation);
		}
        public override void Update(double delta) {
			fungi.movement.Stop();

			fungi.lifetime -= delta;
			if (fungi.lifetime <= 0) {
				if (fungi.source) GD.RandRange(minimum_lifetime, maximum_lifetime);
				else fungi.state.ChangeState("Die");
			}

			fungi.reproduction_delay -= delta;
			if (fungi.reproduction_delay <= 0 && fungi_count < max_fungi_count) {
				fungi.state.ChangeState("Attack");
				fungi.reproduction_delay = GD.RandRange(minimum_spawn_time, fungi.lifetime);
			}
        }
	}
	public class Spore : FungiState {
		public Spore(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.animator.Play("Spore");
			fungi.health.invincible = true;
			fungi.weight = 1000f;
		}
        public override void Update(double delta) {}
		public override void Exit() {
            fungi.health.invincible = false;
			fungi.weight = 1f;
        }
		public override void OnGround() {
			fungi.state.ChangeState("Spawn");
			fungi.GlobalPosition += new Vector2(0, -10);
			fungi.movement.Stop();
		}
	}
	public class Spawn : FungiState {
		public Spawn(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.RandomizeAppearance();
			fungi.animator.Play("Spawn" + fungi.variation);
		}
		public override void OnAnimationFinished() {
			fungi.state.ChangeState("Idle");
		}
	}
	public class Hit : FungiState {
		public Hit(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.animator.Play("Hit" + fungi.variation);
		}
		public override void OnAnimationFinished() {
			fungi.state.ChangeState("Idle");
		}
	}
	public class Attack : FungiState {
		public Attack(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.animator.Play("Attack" + fungi.variation);
			fungi.SpawnSpore();
		}
		public override void OnAnimationFinished() {
			fungi.state.ChangeState("Idle");
		}
	}
	public class Die : FungiState {
		public Die(Fungi instance) : base(instance) {}

		public override void Enter() {
			fungi.animator.Play("Die" + fungi.variation);
			fungi.health.invincible = true;
		}
		public override void OnAnimationFinished() {
			fungi_count -= 1;
			fungi.QueueFree();
		}
	}
}
