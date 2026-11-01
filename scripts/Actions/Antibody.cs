using Godot;

public partial class Antibody : Action {
    [Export] public PackedScene projectile;
    [Export] public int projectile_count = 10;

    private void SpawnProjectile(Character owner, Vector2 aim) {
        float angle_step = 2*Mathf.Pi / projectile_count;

        for (int i = 1; i <= projectile_count; i++) {
            var instance = projectile.Instantiate<ProjectileAntibody>();

            instance.SetOwner(owner);
            instance.Position = owner.Position;
            instance.Rotation = angle_step * i;
            instance.SetAim(aim.Normalized());

            GetTree().Root.GetNode("Main/Entity").AddChild(instance); // Isso chama o Ready
        }
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim);
        }
    }
}