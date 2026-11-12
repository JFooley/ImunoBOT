using Godot;

public partial class ActionMenuIcon : Control {
	[Export] public TextureRect background;
	[Export] public AnimatedSprite2D icon;
	public Action action;

	public void SetAction(Action new_action) {
		if (new_action == null) return;
		action = new_action;
		icon.SpriteFrames = action.icon;
	}
	public void SetSelection(bool selected) {
		if (selected) {
			background.Modulate = new Color(1, 1, 1, 0.25f);
		} else {
			background.Modulate = new Color(1, 1, 1, 0f);
		}
	}
}
