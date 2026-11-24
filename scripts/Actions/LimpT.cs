using System.Collections.Generic;
using Godot;

public partial class LimpT : Action {
    [Export] public PackedScene projectile;
    [Export] public int projectile_count = 5;

    private void SpawnProjectile(Character owner, Vector2 aim) {
        for (int i = 1; i <= projectile_count; i++) {
            SceneManager.InstantiateEntity<ProjectileT>(
                projectile,
                instance => {
                    instance.SetOwner(owner);
                    instance.Position = owner.Position;
                    instance.SetAim(aim.Normalized());
                    instance.SetAimRotation(instance, aim);
                });
        }
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim);
        }
    }
}