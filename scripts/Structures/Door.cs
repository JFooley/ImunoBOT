using Godot;

[Tool]
public partial class Door : Area2D {
	private string _door_id = "";
	private string _next_room = "";
	private string _next_door_id = "";

	[Export] public string door_id {
		get => _door_id;
		set {
			_door_id = value;
			QueueRedraw();
		}
	}
	[Export] public string next_room {
		get => _next_room;
		set {
			_next_room = value;
			QueueRedraw();
		}
	}
	[Export] public string next_door_id {
		get => _next_door_id;
		set {
			_next_door_id = value;
			QueueRedraw();
		}
	}

	[Export] public Vector2 spawn_offset;
	[Export] public CollisionShape2D collision_shape;

	public override void _Ready() {
		if (Engine.IsEditorHint()) {
			QueueRedraw();
			return;
		}

		this.Connect(Door.SignalName.BodyEntered, Callable.From<Node2D>(OnBodyEntered));
	}
	public override void _Draw() {
		if (!Engine.IsEditorHint()) return;

		Font font = ThemeDB.FallbackFont;
		if (font == null) return;

		const int fontSize = 8;
		const float padding = 3;
		string[] lines = {
			$"ID: {DisplayValue(door_id)}",
			$"Cena: {DisplayRoomName(next_room)}",
			$"Porta: {DisplayValue(next_door_id)}"
		};

		float textWidth = 0;
		foreach (string line in lines) {
			textWidth = Mathf.Max(textWidth, font.GetStringSize(line, HorizontalAlignment.Left, -1, fontSize).X);
		}

		float lineHeight = font.GetHeight(fontSize);
		Vector2 labelPosition = new(5, -5 - (lineHeight + padding) * lines.Length);
		Vector2 labelSize = new(textWidth + padding * 2, lineHeight * lines.Length + padding * 2);
		DrawRect(new Rect2(labelPosition, labelSize), new Color(0, 0, 0, 0.8f));

		for (int i = 0; i < lines.Length; i++) {
			Vector2 baseline = labelPosition + new Vector2(padding, padding + font.GetAscent(fontSize) + lineHeight * i);
			DrawString(font, baseline, lines[i], HorizontalAlignment.Left, -1, fontSize, Colors.White);
		}
	}

	private static string DisplayValue(string value) {
		return string.IsNullOrEmpty(value) ? "(vazio)" : value;
	}
	private static string DisplayRoomName(string roomPath) {
		if (string.IsNullOrEmpty(roomPath)) return "(vazio)";

		string normalizedPath = roomPath.Replace('\\', '/');
		return normalizedPath[(normalizedPath.LastIndexOf('/') + 1)..];
	}

	private void OnBodyEntered(Node2D body) {
		if (body is Character character && character.type == Entity.CharacterType.Player) {
			CallDeferred(nameof(ChangeRoom),
				character.GlobalPosition.X - GlobalPosition.X,
				character.GlobalPosition.Y - GlobalPosition.Y);
		}
	}

	private void ChangeRoom(float player_x_offset, float player_y_offset) {
		if (string.IsNullOrEmpty(next_room)) {
			GD.PrintErr($"Next room não definido em: {GetPath()}");
			return;
		}

		float spawn_x_offset = player_x_offset == 0
			? spawn_offset.X
			: -Mathf.Sign(player_x_offset) * Mathf.Abs(spawn_offset.X);
		Vector2 player_offset = new(spawn_x_offset, player_y_offset);
		RoomManager.LoadNextRoom(next_room, player_offset, next_door_id);

		DataManager.UpdateMap(next_room, next_door_id, player_offset);
	}
}