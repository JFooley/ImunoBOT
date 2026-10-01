using Godot;

public partial class RoomManager : Node {
	public static Character player;
	public static Camera camera;
	public static Room current_room;

	public static double room_change_cooldown;

	[Export] private Character player_reference;
	[Export] private Camera camera_reference;
	[Export] private Room starting_room;

	public override void _Ready() {
		player = player_reference;
		camera = camera_reference;
		current_room = starting_room;
	}
    public override void _Process(double delta) {
        if (camera.room == null) camera.SetRoom(current_room);

		if (room_change_cooldown > 0) {
			room_change_cooldown -= delta;
		}
    }


	public static void LoadNextRoom(string next_room, Vector2 spawn_position) {
		room_change_cooldown = 0.2;
		
		player.GlobalPosition = spawn_position;

		Room room = GD.Load<PackedScene>(next_room).Instantiate<Room>();
		camera.GetParent().AddChild(room);
		current_room.QueueFree();
		current_room = room;

		camera.SetRoom(current_room);
	}
}