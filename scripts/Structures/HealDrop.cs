using Godot;

public partial class HealDrop : Node2D {
	[Export] private Area2D trigger;
	[Export] private AnimationPlayer animator;
	private bool collected;
	private ImunoBot pendingPlayer;

	public override void _Ready() {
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
		if (player.health.life_points >= player.health.max_life_points) return;

		collected = true;
		pendingPlayer = player;
		trigger.SetDeferred(Area2D.PropertyName.Monitoring, false);
		animator.Play("Pickup");
	}

	private void OnAnimationFinished(StringName animationName) {
		if (animationName != "Pickup") return;

		if (pendingPlayer == null || !GodotObject.IsInstanceValid(pendingPlayer) || pendingPlayer.health == null) {
			GD.PrintErr("Não foi possível curar: jogador indisponível.");
			QueueFree();
			return;
		}

		pendingPlayer.health.HealToMaximum();
		QueueFree();
	}
}