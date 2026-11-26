using System.Collections.Generic;
using Godot;

public partial class Antibody : Action {
    [Export] public PackedScene projectile;
    [Export] public int projectile_count = 10;
    public List<ProjectileAntibody> active_projectiles = new List<ProjectileAntibody>{};

    public static Dictionary<Entity.CharacterType, int> antigen_count = new Dictionary<Entity.CharacterType, int>();

    public static void SetAntigen(Dictionary<Entity.CharacterType, int> count) {
        antigen_count = count;
    }
    public static void AddAntigen(Entity.CharacterType type) {
        antigen_count[type] = antigen_count.GetValueOrDefault(type, 1) + 1;
    }
    public static int GetAntigenCount(Entity.CharacterType type) {
        return antigen_count.GetValueOrDefault(type, 1);
    }
    public override void ResetRuntimeState() {
        base.ResetRuntimeState();
        foreach (ProjectileAntibody projectileInstance in active_projectiles) {
            if (GodotObject.IsInstanceValid(projectileInstance)) {
                projectileInstance.QueueFree();
            }
        }
        active_projectiles.Clear();
    }
    private void SpawnProjectile(Character owner, Vector2 aim) {
        float angle_step = 2*Mathf.Pi / projectile_count;

        for (int i = 1; i <= projectile_count; i++) {
            ProjectileAntibody instance = SceneManager.InstantiateEntity<ProjectileAntibody>(
                projectile,
                projectileInstance => {
                    projectileInstance.SetOwner(owner);
                    projectileInstance.Position = owner.Position;
                    projectileInstance.SetAim(aim.Normalized());
                    projectileInstance.SetAimRotation(projectileInstance, Vector2.FromAngle(angle_step * i));
                }
            );

            if (instance != null) {
                active_projectiles.Add(instance);
            }
        }
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.UseIfAvaliable()) {
            this.SpawnProjectile(owner, aim);
        }
    }
}