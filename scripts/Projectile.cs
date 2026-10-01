using Godot;

public partial class Projectile : Character {
    public Area2D hitbox;
    public FlyingMovement movement;
    public Character owner;
    private float max_distance = 1000;

    public override void _Process(double delta) {
        if (this.Position.DistanceTo(owner.Position) > this.max_distance) {
            this.QueueFree();
        }
    }
    public virtual void SetAim(Vector2 aim) {
        this.aim = aim;
    }
    public void SetOwner(Character character) {
        this.owner = character;
    }
}
