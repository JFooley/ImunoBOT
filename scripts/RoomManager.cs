using System.Linq;
using Godot;

public partial class RoomManager : Node {
	public static Character player;
	public static Camera camera;
	public static Room current_room;
	public static Node map;
	public static Node entities;

	[Export] private Node map_reference;
	[Export] private Node entities_reference;
	[Export] private Character player_reference;
	[Export] private Camera camera_reference;

	public static string room;
	public static string last_door;

	public override void _Ready() {
		player = player_reference;
		camera = camera_reference;
		current_room = null;
		map = map_reference;
		entities = entities_reference;
		room = "";
		last_door = "";
	}
    public override void _Process(double delta) {
        if (camera != null && current_room != null && camera.room == null) {
            camera.SetRoom(current_room);
        }
	}

	public static void LoadNextRoom(string next_room, Vector2 player_offset, string next_door_id) {
		PackedScene packedRoom = GD.Load<PackedScene>(next_room);
		if (packedRoom == null) {
			GD.PrintErr($"Não foi possível carregar a sala: {next_room}");
			return;
		}

		Room room = packedRoom.Instantiate<Room>();
		map.AddChild(room);

		Door nextDoor = room.FindDoor(next_door_id);
		if (nextDoor == null) {
			GD.PrintErr($"Saída '{next_door_id}' não encontrada na sala: {next_room}");
			room.QueueFree();
			return;
		}

		player.GlobalPosition = nextDoor.GlobalPosition + player_offset;

		current_room?.QueueFree();
		current_room = room;

		entities.GetChildren().ToList().ForEach(entity => { if (entity != player) {entity.QueueFree();}});

		camera.SetRoom(current_room);
		camera.SnapToTarget();

		RoomManager.room = next_room;
		RoomManager.last_door = next_door_id;
	}

	public static bool LoadSavedRoom(string room_path, string last_door_id, Vector2 player_position) {
		if (string.IsNullOrEmpty(room_path)) {
			return false;
		}

		PackedScene packedRoom = GD.Load<PackedScene>(room_path);
		if (packedRoom == null) {
			GD.PrintErr($"Não foi possível carregar a sala salva: {room_path}");
			return false;
		}

		Room room = packedRoom.Instantiate<Room>();
		map.AddChild(room);
		current_room?.QueueFree();
		current_room = room;
		player.GlobalPosition = player_position;

		entities.GetChildren().ToList().ForEach(entity => {
			if (entity != player) {
				entity.QueueFree();
			}
		});

		camera.SetRoom(current_room);
		camera.SnapToTarget();
		RoomManager.room = room_path;
		RoomManager.last_door = last_door_id;
		return true;
	}
}