using Godot;

public partial class ActionDrop : Node2D {
	[Export] public int action_id;
	[Export] public int drop_id;
	[Export] private Area2D trigger;
	[Export] private AnimationPlayer animator;

	private bool collected;
	private ImunoBot pendingPlayer;
	private string pendingActionPath;
	private string flag => $"ActionDrop:{drop_id}";

	public override void _Ready() {
		if (DataManager.CheckFlag(flag)) {
			QueueFree();
			return;
		}

		trigger ??= GetNodeOrNull<Area2D>("Area2D");
		animator ??= GetNodeOrNull<AnimationPlayer>("AnimationPlayer");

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
		if (player.action_manager == null) {
			GD.PrintErr($"ActionManager não definido no jogador: {player.GetPath()}");
			return;
		}
		if (player.action_manager.actions_ids.Contains(action_id)) return;

		string actionPath = DataManager.ActionPathForId(action_id);
		if (string.IsNullOrEmpty(actionPath)) {
			GD.PrintErr($"ID de action inválido no coletável {GetPath()}: {action_id}");
			return;
		}

		collected = true;
		pendingPlayer = player;
		pendingActionPath = actionPath;
		trigger.SetDeferred(Area2D.PropertyName.Monitoring, false);
		animator.Play("Pickup");
	}

	private void OnAnimationFinished(StringName animationName) {
		if (animationName != "Pickup") return;

		if (pendingPlayer == null || !GodotObject.IsInstanceValid(pendingPlayer) || pendingPlayer.action_manager == null) {
			GD.PrintErr($"Não foi possível adicionar a action {action_id}: jogador indisponível.");
			QueueFree();
			return;
		}

		Action action = pendingPlayer.action_manager.AddAction(pendingActionPath);
		if (action != null) {
			DataManager.SetFlag(flag);
			ActionMenu actionMenu = pendingPlayer.GetNodeOrNull<ActionMenu>("../../UI/ActionMenu");
			if (actionMenu == null) {
				GD.PrintErr($"ActionMenu não encontrado para o jogador: {pendingPlayer.GetPath()}");
			} else {
				actionMenu.OpenForAction(action.id);
			}
		}

		QueueFree();
	}
}
