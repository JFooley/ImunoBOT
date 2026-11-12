using System.Linq;
using Godot;

public partial class RoomManager : Node {
	public static Character player;
	public static Camera camera;
	public static Room current_room;
	public static Node map;
	public static Node entity;

	[Export] private Node map_reference;
	[Export] private Node entity_reference;
	[Export] private Character player_reference;
	[Export] private Camera camera_reference;
	[Export] private Room starting_room;

	public override void _Ready() {
		player = player_reference;
		camera = camera_reference;
		current_room = starting_room;
		map = map_reference;
		entity = entity_reference;
	}
    public override void _Process(double delta) {
        if (camera.room == null) camera.SetRoom(current_room);
	}

	public static void LoadNextRoom(string next_room, Vector2 player_offset, string next_door_id) {
		PackedScene room_scene = GD.Load<PackedScene>(next_room);
		Room room = room_scene.Instantiate<Room>();
		map.AddChild(room);

		Door nextDoor = room.FindDoor(next_door_id);
		if (nextDoor == null) {
			GD.PrintErr($"Saída '{next_door_id}' não encontrada na sala: {next_room}");
			room.QueueFree();
			return;
		}

		player.GlobalPosition = nextDoor.GlobalPosition + player_offset;

		current_room.QueueFree();
		current_room = room;

		entity.GetChildren().ToList().ForEach(entity => { if (entity != player) {entity.QueueFree();}});

		camera.SetRoom(current_room);
		camera.GlobalPosition = player.GlobalPosition + new Vector2(0, camera.offset_Y);
	}
}