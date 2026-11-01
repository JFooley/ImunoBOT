using Godot;

public partial class Character : Entity {
    public Vector2 aim = new Vector2(1, 0);
    public Health health;

    [Export] public float weight = 1f;
}
