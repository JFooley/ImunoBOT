using Godot;
using System.Collections.Generic;

public partial class Lifebar : Control {
	[Export] public ImunoBot player;
	public List<AnimatedSprite2D> points;
	public Health info => player.health;

	public override void _Ready() {
		points = new List<AnimatedSprite2D>();

		foreach (Node child in GetNode<Node2D>("Points").GetChildren()) {
			if (child is AnimatedSprite2D point) {
				points.Add(point);
			}
		}

		info.Connect(Health.SignalName.Damaged, Callable.From(this.UpdateValue));
		info.Connect(Health.SignalName.Healed, Callable.From(this.UpdateValue));

		UpdateValue();

		Visible = true;
	}

    public override void _Process(double delta) {
        if (Input.IsActionJustPressed("Pause")) {
			this.Visible = !this.Visible;
		}
    }


	public void UpdateValue() {
		int life = info.life_points;
		int shield = info.shield;
		int max = info.max_life_points;

		for (int i = 0; i < points.Count; i++) {
			if (i >= max) {
				points[i].Play("Disabled");
				continue;
			}

			points[i].Visible = true;

			if (i < life) {
				points[i].Play("Full");
			}
			else if (i < life + shield) {
				points[i].Play("Shield");
			}
			else {
				points[i].Play("Empty");
			}
		}
	}
}
