using Godot;

public partial class Room : Node2D {
	[Export] public TileMapLayer terrain;

	public Door FindDoor(string doorId) {
		if (string.IsNullOrEmpty(doorId)) return null;
		return FindDoorRecursive(this, doorId);
	}
	private static Door FindDoorRecursive(Node node, string doorId) {
		foreach (Node child in node.GetChildren()) {
			if (child is Door door && door.door_id == doorId) return door;

			Door foundDoor = FindDoorRecursive(child, doorId);
			if (foundDoor != null) return foundDoor;
		}

		return null;
	}
}
