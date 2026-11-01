using Godot;

public partial class ActionMenuIcon : Control {
	[Export] public TextureRect background;
	[Export] public AnimatedSprite2D icon;
	[Export] public Label status;
	public Action action;

	public void SetAction(Action new_action) {
		action = new_action;
		icon.SpriteFrames = action.icon;
	}
	public void SetStatus(Action main, Action alt) {
		if (action == main) status.Text = "X";
		else if (action == alt) status.Text = "Y";
		else status.Text = "";
	}
	public void SetSelection(bool selected) {
		if (selected) {
			background.Modulate = new Color(1, 1, 1, 0.25f);
		} else {
			background.Modulate = new Color(1, 1, 1, 0f);
		}
	}
}
