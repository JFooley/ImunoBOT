using System.Collections.Generic;
using Godot;

public partial class BacteriaPlus : Character {
	public const float Speed = 150f;
	private const string ScenePath = "res://scenes/entity/bacteria_plus.tscn";
	private const int MinimumChainLength = 3;
	private const int MaximumChainLength = 10;
	private const float SegmentSpacing = 4f;
	private const float FollowResponsiveness = 4f;
	private const float OrbitAngularSpeed = 0.8f;
	private static readonly Vector2 OrbitRadius = new(80f, 55f);

	[Export] public float damage = 3f;
	[Export] public float push_force = 100f;

	private Area2D logicCollider;
	private FlyingMovement movement;
	private BacteriaPlus leader;
	private BacteriaPlus follower;
	private Vector2 orbitCenter;
	private float orbitPhase;
	private double orbitTime;
	private double patternChangeTimer;
	private bool figureEight;

	public override void _Ready() {
		initial_state = "Idle";
		type = CharacterType.BacteriaPlus;
		team = CharacterTeam.Enemy;

		animator = GetNode<AnimationPlayer>("AnimationPlayer");
		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		logicCollider = GetNode<Area2D>("AnimatedSprite2D/LogicCollider");
		state = GetNode<StateMachine>("StateMachine");
		movement = GetNode<FlyingMovement>("Behaviours/FlyingMovement");
		health = GetNode<Health>("Behaviours/Health");

		health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
		animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
		logicCollider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));

		var states = new Dictionary<string, State>() {
			{"Idle", new Idle(this)},
			{"Hit", new Hit(this)},
			{"Die", new Die(this)}
		};
		state.SetStates(initial_state, states);

		if (leader == null) {
			InitializeHeadMovement();
			CallDeferred(nameof(SpawnChain));
		}
	}
	public override void _Process(double delta) {
		if (leader != null && !GodotObject.IsInstanceValid(leader)) {
			leader = null;
			InitializeHeadMovement();
		}
	}

	private void InitializeHeadMovement() {
		figureEight = GD.Randf() < 0.5f;
		orbitPhase = (float) GD.RandRange(0.0, Mathf.Pi * 2.0);
		orbitTime = 0;
		orbitCenter = GlobalPosition - GetOrbitOffset(orbitPhase, figureEight);
		patternChangeTimer = GD.RandRange(6.0, 10.0);
	}
	private void UpdateHeadMovement(double delta) {
		patternChangeTimer -= delta;
		if (patternChangeTimer <= 0) {
			figureEight = !figureEight;
			float angle = orbitPhase + (float) orbitTime * OrbitAngularSpeed;
			orbitCenter = GlobalPosition - GetOrbitOffset(angle, figureEight);
			patternChangeTimer = GD.RandRange(6.0, 10.0);
		}

		orbitTime += delta;
		float currentAngle = orbitPhase + (float) orbitTime * OrbitAngularSpeed;
		Vector2 targetPosition = orbitCenter + GetOrbitOffset(currentAngle, figureEight);
		Vector2 velocity = GetOrbitVelocity(currentAngle, figureEight) +
			(targetPosition - GlobalPosition) * FollowResponsiveness;
		movement.SetVelocity(velocity, Mathf.Min(Speed, velocity.Length()));
	}
	private static Vector2 GetOrbitOffset(float angle, bool figureEight) {
		if (figureEight) {
			return new Vector2(
				OrbitRadius.X * Mathf.Sin(angle),
				OrbitRadius.Y * 0.5f * Mathf.Sin(2f * angle)
			);
		}

		return new Vector2(
			OrbitRadius.X * Mathf.Cos(angle),
			OrbitRadius.Y * Mathf.Sin(angle)
		);
	}
	private static Vector2 GetOrbitVelocity(float angle, bool figureEight) {
		if (figureEight) {
			return new Vector2(
				OrbitRadius.X * OrbitAngularSpeed * Mathf.Cos(angle),
				OrbitRadius.Y * OrbitAngularSpeed * Mathf.Cos(2f * angle)
			);
		}

		return new Vector2(
			-OrbitRadius.X * OrbitAngularSpeed * Mathf.Sin(angle),
			OrbitRadius.Y * OrbitAngularSpeed * Mathf.Cos(angle)
		);
	}
	private void FollowLeader() {
		Vector2 direction = leader.GlobalPosition - GlobalPosition;
		if (leader.Velocity.LengthSquared() > 0.001f) {
			direction -= leader.Velocity.Normalized() * SegmentSpacing;
		}

		float distance = direction.Length();
		if (distance < 1f) {
			movement.Stop();
			return;
		}

		movement.SetVelocity(direction, Mathf.Min(BacteriaPlus.Speed, distance * FollowResponsiveness));
	}
	private void SpawnChain() {
		Node container = GetParent();
		if (container == null) {
			GD.PrintErr($"Não foi possível gerar a cadeia de bactérias sem um nó pai: {GetPath()}");
			return;
		}

		PackedScene packedScene = GD.Load<PackedScene>(ScenePath);
		if (packedScene == null) {
			GD.PrintErr($"Não foi possível carregar a cena da Bacteria Plus: {ScenePath}");
			return;
		}

		int chainLength = Mathf.Min(
			MaximumChainLength,
			MinimumChainLength + (int) (GD.Randf() * (MaximumChainLength - MinimumChainLength + 1))
		);
		BacteriaPlus previous = this;
		for (int index = 1; index < chainLength; index++) {
			if (packedScene.Instantiate() is not BacteriaPlus segment) {
				GD.PrintErr($"A cena não contém uma entidade BacteriaPlus: {ScenePath}");
				return;
			}

			segment.leader = previous;
			previous.follower = segment;
			container.AddChild(segment);
			segment.GlobalPosition = previous.GlobalPosition - Vector2.Right * SegmentSpacing;
			previous = segment;
		}
	}
	private void UnlinkFromChain() {
		BacteriaPlus previous = leader != null && GodotObject.IsInstanceValid(leader) ? leader : null;
		BacteriaPlus next = follower != null && GodotObject.IsInstanceValid(follower) ? follower : null;

		if (previous != null) {
			previous.follower = null;
		}
		if (next != null) {
			next.leader = null;
			next.InitializeHeadMovement();
		}

		leader = null;
		follower = null;
	}

	public class BacteriaState : State {
		protected BacteriaPlus bacteria;
		public BacteriaState(BacteriaPlus instance) {
			bacteria = instance;
		}

        public override void Update(double delta) {
			if (bacteria.leader == null) {
				bacteria.UpdateHeadMovement(delta);
			} else {
				bacteria.FollowLeader();
			}
        }
		public override void OnDamage() {
			if (bacteria.state.current_state is not Die) {
				bacteria.state.ChangeState(bacteria.health.dead ? "Die" : "Hit");
			}
		}
		public override void OnLogicCollision(Area2D area) {
			if (bacteria.state.current_state is Die) return;
            if (FindCharacter(area) is Character target && target.team != bacteria.team) {
                target.health.Damage(bacteria.damage);
				target.Velocity += bacteria.push_force / target.weight * (target.GlobalPosition - bacteria.GlobalPosition + (target.GlobalPosition - bacteria.GlobalPosition)).Normalized();
            }
        }
	}
	public class Idle : BacteriaState {
		public Idle(BacteriaPlus instance) : base(instance) {}

		public override void Enter() {
			bacteria.animator.Play("Idle");
		}
	}
	public class Hit : BacteriaState {
		public Hit(BacteriaPlus instance) : base(instance) {}

		public override void Enter() {
			bacteria.animator.Play("Hit");
		}
		public override void OnAnimationFinished() {
			bacteria.state.ChangeState("Idle");
		}
	}
	public class Die : BacteriaState {
		public Die(BacteriaPlus instance) : base(instance) {}

		public override void Enter() {
			bacteria.UnlinkFromChain();
			bacteria.movement.Stop();
			bacteria.health.invincible = true;
			bacteria.animator.Play("Die");
		}
        public override void Update(double delta) {
            bacteria.movement.Stop();
        }
		public override void OnAnimationFinished() {
			bacteria.QueueFree();
		}
	}
}
