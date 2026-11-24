using Godot;

public partial class Entity : CharacterBody2D {
    public string initial_state;

    public CollisionShape2D physics_collider;
    public Area2D logic_collider;

    public StateMachine state;

	public AnimatedSprite2D sprite;
    public AnimationPlayer animator;
    public float facing => sprite.Scale.X;

    public enum CharacterType {
        Default,
        Player,
        NPC,
        Projectile,
        Fungi, 
        BacteriaPlus, 
        BacteriaMinus, 
        VirusEnv, 
        Virus,
        Parasite, 
        InfectedCell
    };

    public CharacterType type = CharacterType.Default;

    public enum CharacterTeam {
        Default, 
        Ally, 
        Enemy
    };
    
    public CharacterTeam team = CharacterTeam.Default;

    public void SetFacing(Vector2 aim) {
        if (!Mathf.IsZeroApprox(aim.X)) {
            sprite.Scale = new Vector2(Mathf.Sign(aim.X), sprite.Scale.Y);
        }
    }

    public void SetAimRotation(Node2D target, Vector2 aim) {
        if (Mathf.IsZeroApprox(aim.LengthSquared())) {
            return;
        }

        target.Rotation = aim.Angle();

        var horizontalDirection = Mathf.Cos(target.Rotation);
        if (Mathf.IsZeroApprox(horizontalDirection)) {
            horizontalDirection = sprite is null ? target.Scale.X : facing;
        }

        target.Scale = new Vector2(
            Mathf.Abs(target.Scale.X),
            Mathf.Abs(target.Scale.Y) * (horizontalDirection < 0 ? -1 : 1)
        );
    }
}
