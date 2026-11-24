using Godot;

public partial class HealthDrop : Node2D {
	[Export] private Area2D trigger;
	[Export] private AnimationPlayer animator;
	[Export] public int drop_id;
	private bool collected;
	private ImunoBot pendingPlayer;
	private string flag => $"HealthDrop:{drop_id}";

	public override void _Ready() {
		if (DataManager.CheckFlag(flag)) {
			QueueFree();
			return;
		}

		trigger ??= GetNodeOrNull<Area2D>("Area2D");
		animator ??= GetNodeOrNull<AnimationPlayer>("Animator");

		if (trigger == null) {
			GD.PrintErr($"Area2D não definido em: {GetPath()}");
			return;
		}
		if (animator == null) {
			GD.PrintErr($"AnimationPlayer não definido em: {GetPath()}");
			return;
		}

		trigger.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(OnBodyEntered));
		animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>(OnAnimationFinished));
	}

	private void OnBodyEntered(Node2D body) {
		if (collected || body is not ImunoBot player) return;
		if (player.health == null) {
			GD.PrintErr($"Health não definido no jogador: {player.GetPath()}");
			return;
		}
		if (player.health.max_life_points >= Health.MaximumLifePoints) return;

		collected = true;
		pendingPlayer = player;
		trigger.SetDeferred(Area2D.PropertyName.Monitoring, false);
		animator.Play("Pickup");
	}

	private void OnAnimationFinished(StringName animationName) {
		if (animationName != "Pickup") return;

		if (pendingPlayer == null || !GodotObject.IsInstanceValid(pendingPlayer) || pendingPlayer.health == null) {
			GD.PrintErr("Não foi possível aumentar a vida máxima: jogador indisponível.");
			QueueFree();
			return;
		}

		pendingPlayer.health.IncreaseMaxLife();
		DataManager.SetFlag(flag);
		QueueFree();
	}
}
