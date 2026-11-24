using Godot;
using System.Collections.Generic;

public partial class Lifebar : Control {
	[Export] public ImunoBot player;
	[Export] public AnimationPlayer animator;

	public List<AnimatedSprite2D> points;
	public Health info => player.health;
	private int previous_life = -1;
	private int previous_shield = -1;
	private int previous_max = -1;

	public override void _Ready() {
		ProcessMode = ProcessModeEnum.Always;
		Visible = true;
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
	public void UpdateValue() {
		int life = info.life_points;
		int shield = info.shield;
		int max = info.max_life_points;

		for (int i = 0; i < points.Count; i++) {
			if (previous_life < 0 || previous_shield < 0 || previous_max < 0) {
				SetPoint(i, life, shield, max);
			}
			else {
				string previous_state = GetPointState(i, previous_life, previous_shield, previous_max);
				string state = GetPointState(i, life, shield, max);

				if (state != previous_state) {
					SetPoint(i, life, shield, max);
				}
			}
		}

		previous_life = life;
		previous_shield = shield;
		previous_max = max;
	}
	public void SetHudVisible(bool visible) {
		animator.Play(visible ? "Open" : "Close");
	}
	private string GetPointState(int index, int life, int shield, int max) {
		if (index >= max) return "Disabled";
		if (index < life) return "Full";
		if (index < life + shield) return "Shield";
		return "Empty";
	}
	private void SetPoint(int index, int life, int shield, int max) {
		if (index >= max) {
			points[index].Play("Disabled");
			return;
		}

		points[index].Visible = true;
		points[index].Play(GetPointState(index, life, shield, max));
	}
}
