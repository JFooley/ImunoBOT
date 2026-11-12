using Godot;

public partial class Projectile : Entity {
    public Area2D hitbox;
    public Area2D hurtbox;
    public Movement movement;
    public Character owner;
    public Vector2 aim = new Vector2(1, 0);
    private float max_distance = 1000;

    public override void _Process(double delta) {
        if (this.Position.DistanceTo(owner.Position) > this.max_distance) {
            this.QueueFree();
        }
    }
    public virtual void SetAim(Vector2 aim) {
        this.aim = aim;
        this.SetAimRotation(this, aim);
    }
    public void SetOwner(Character character) {
        this.owner = character;
    }
}
