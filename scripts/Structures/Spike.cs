using Godot;

public partial class Spike : Area2D {
	[Export] public float damage = 1;
	private bool active = false;

	public override void _Ready() {
		this.Connect(SignalName.BodyEntered, Callable.From<Node2D>(_ => active = true));
		this.Connect(SignalName.BodyExited, Callable.From<Node2D>(_ => active = false));
	}
    public override void _Process(double delta) {
		if (active) {
		    foreach (Node2D body in this.GetOverlappingBodies()) {
				DoDamage(body);
			}	
		}
    }


	public void DoDamage(Node2D body) {
		if (body is Character target) {
			target.health.Damage(damage);
		}
	} 
}