using System.Collections.Generic;
using Godot;

public partial class Antibody : Action {
    [Export] public PackedScene projectile;
    [Export] public int projectile_count = 10;
    public List<ProjectileAntibody> active_projectiles = new List<ProjectileAntibody>{};

    public static Dictionary<Entity.CharacterType, int> antigen_count = new Dictionary<Entity.CharacterType, int>();

    public static void AddAntigen(Entity.CharacterType type) {
        antigen_count[type] = antigen_count.GetValueOrDefault(type, 1) + 1;
    }
    public static int GetAntigenCount(Entity.CharacterType type) {
        return antigen_count.GetValueOrDefault(type, 1);
    }

    private void SpawnProjectile(Character owner, Vector2 aim) {
        float angle_step = 2*Mathf.Pi / projectile_count;

        for (int i = 1; i <= projectile_count; i++) {
            var instance = projectile.Instantiate<ProjectileAntibody>();

            instance.SetOwner(owner);
            instance.Position = owner.Position;
            instance.SetAim(aim.Normalized());
            instance.SetAimRotation(instance, Vector2.FromAngle(angle_step * i));

            active_projectiles.Add(instance);

            GetTree().Root.GetNode("Main/Entity").AddChild(instance); // Isso chama o Ready
        }
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim);
        }
    }
}