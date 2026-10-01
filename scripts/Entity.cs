using Godot;

public partial class Entity : CharacterBody2D {
    public string initial_state;
    public CollisionShape2D collider;

    public StateMachine state;
	public AnimatedSprite2D animator;
}
