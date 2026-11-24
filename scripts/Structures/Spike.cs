using Godot;

public partial class Spike : Area2D {
	[Export] public float damage;
	[Export] public float pushback = 300f;
	private bool active = false;

	public override void _Ready() {
		Connect(SignalName.AreaEntered, Callable.From<Area2D>(_ => active = true));
		Connect(SignalName.AreaExited, Callable.From<Area2D>(_ => active = false));
	}
    public override void _Process(double delta) {
		if (active) {
		    foreach (Node2D obj in GetOverlappingBodies()) {
				if (obj is Character target && target.team is Entity.CharacterTeam.Ally && target.health.can_be_damaged) {
					target.health.Damage(damage);
					target.Velocity = new Vector2(target.Velocity.X, -pushback);
				}
			}	
		}
    }

}