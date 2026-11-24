using System.Collections.Generic;
using Godot;

public partial class Room : Node2D {
	[Export] public TileMapLayer terrain;
	[Export] public int id;
	[Export] public bool clear;

	[Export] private Node entity_node;

	public override void _Ready() {
		CallDeferred(nameof(LoadEntities));
	}

	private void LoadEntities() {
		if (this != RoomManager.current_room) return;
		if (entity_node == null) return;
		if (RoomManager.entities == null) {
			GD.PrintErr($"Não foi possível carregar as entidades da sala {id}: contêiner de entidades não encontrado.");
			return;
		}

		if (DataManager.cleared_rooms.Contains(id)) {
			foreach (Node entity in entity_node.GetChildren()) {
				entity.QueueFree();
			}
			return;
		}

		foreach (Node entity in entity_node.GetChildren()) {
			entity.Reparent(RoomManager.entities, true);
		}
	}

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
