using Godot;

public partial class Door : Area2D {
	[Export] public string next_room;
	[Export] public Vector2 spawn_offset;

	public override void _Ready() {
		this.Connect(Door.SignalName.BodyEntered, Callable.From<Node2D>(OnBodyEntered));
	}

	private void OnBodyEntered(Node2D body) {
		if (body is Character character && character.type == Entity.CharacterType.Player && RoomManager.room_change_cooldown <= 0) {
			CallDeferred(nameof(ChangeRoom), character.GlobalPosition.Y - this.GlobalPosition.Y);
		}
	}

	private void ChangeRoom(float player_y_offset) {		
		if (string.IsNullOrEmpty(next_room)) {
			GD.PrintErr($"Next room não definido em: {GetPath()}");
			return;
		}

		RoomManager.LoadNextRoom(next_room, GlobalPosition + new Vector2(0, player_y_offset) + spawn_offset);
	}
}