using Godot;

public partial class Character : Entity {
    public Vector2 aim = new Vector2(1, 0);
    public Area2D hurtbox;
    public Health health;
    public float facing => animator.Scale.X;
}
