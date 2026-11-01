using Godot;

public partial class Entity : CharacterBody2D {
    public string initial_state;

    public CollisionShape2D physics_collider;
    public Area2D logic_collider;

    public StateMachine state;

	public AnimatedSprite2D sprite;
    public AnimationPlayer animator;
    public float facing => sprite.Scale.X;

    public enum CharacterType {Default, Player, NPC, Projectile, Fungi, BacteriaPlus, BacteriaMinus, VirusEnv, Virus, Parasite};
    public CharacterType type = CharacterType.Default;

    public enum CharacterTeam {Default, Ally, Enemy};
    public CharacterTeam team = CharacterTeam.Default;

    public void SetFacing(Vector2 aim) {
        sprite.Scale = new Vector2(aim.Sign().X != 0 ? aim.Sign().X : 1, sprite.Scale.Y);
    }
}
