using Godot;

public partial class Camera : Camera2D {
	[Export] public Node2D target;
	public Room room;
	public TileMapLayer terrain;

	[Export] public float lerp_X = 0.1f;
	[Export] public float lerp_Y = 0.1f;
	[Export] public float offset_Y = 0f;

	private Rect2 map_rect;

	public override void _Process(double delta) {
		FollowTarget();
		LimitCamera();
	}

	public void SetRoom(Room room) {
		this.room = room;
		UpdateTerrain();
	}
	public void UpdateTerrain() {
		this.terrain = room.terrain;
		CalculateMapLimits();
	}
	public void SetTarget(Node2D new_target) {
		this.target = new_target;
	}
	private void CalculateMapLimits() {
		Rect2I used_rect = terrain.GetUsedRect();

		Vector2 tile_size = terrain.TileSet.TileSize;

		Vector2 map_position = used_rect.Position * tile_size;
		Vector2 map_size = used_rect.Size * tile_size;

		Vector2 top_left = terrain.ToGlobal(map_position);
		Vector2 top_right = terrain.ToGlobal(map_position + new Vector2(map_size.X, 0));
		Vector2 bottom_left = terrain.ToGlobal(map_position + new Vector2(0, map_size.Y));
		Vector2 bottom_right = terrain.ToGlobal(map_position + map_size);
		Vector2 min = top_left.Min(top_right).Min(bottom_left).Min(bottom_right);
		Vector2 max = top_left.Max(top_right).Max(bottom_left).Max(bottom_right);

		map_rect = new Rect2(min, max - min);
	}
	public void FollowTarget() {
		this.Position = new Vector2(
			Mathf.Lerp(this.Position.X, target.Position.X, lerp_X),
			Mathf.Lerp(this.Position.Y, target.Position.Y + offset_Y, lerp_Y)
		);
	}
	private void LimitCamera() {
		if (map_rect == default) return;
		Vector2 half_viewport = GetViewportRect().Size / (2.0f * Zoom);

		float min_x = map_rect.Position.X + half_viewport.X;
		float max_x = map_rect.End.X - half_viewport.X;

		float min_y = map_rect.Position.Y + half_viewport.Y;
		float max_y = map_rect.End.Y - half_viewport.Y;

		Position = new Vector2(
			Mathf.Clamp(Position.X, min_x, max_x),
			Mathf.Clamp(Position.Y, min_y, max_y)
		);
	}
}