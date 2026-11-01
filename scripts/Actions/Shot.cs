using Godot;

public partial class Shot : Action {
    [Export] public PackedScene projectile;
    [Export] public float fixed_offset = 20;
    [Export] public float increasing_offset = 0;
    [Export] public float Y_axis_bias = 0.6f;
    [Export] public int projectile_count = 1;

    private void SpawnProjectile(Character owner, Vector2 aim, Vector2 position) {
        aim.Y *= Y_axis_bias;

        for (int i = 0; i < projectile_count; i++) {
            var instance = projectile.Instantiate<Projectile>();

            instance.SetOwner(owner);
            instance.GlobalPosition = position + aim.Normalized() * (fixed_offset + increasing_offset * i);
            instance.GlobalRotation = aim.Angle();
            instance.SetAim(aim.Normalized());

            GetTree().Root.GetNode("Main/Entity").AddChild(instance); // Isso chama o Ready, por isso deixar por ultimo
        }
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim, position);
        }
    }
    public override void OnHold(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_hold && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim, position);
        }
    }
    public override void OnRelease(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_release && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim, position);
        }
    }
}