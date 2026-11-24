using System;
using System.Collections.Generic;
using Godot;

public partial class ActionMenuIcon : Control {
	[Export] private AnimatedSprite2D icon;
	[Export] private AnimatedSprite2D cursor;
	[Export] private AnimationPlayer animator;

	[ExportGroup("Info")]
	[Export] public int action_id;
	[Export] public bool A_type = true;
	public Action action;

	public override void _Ready() {
		animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>(OnAnimationFinished));
	}

	public bool FindAction(List<Action> actions) {
		foreach (Action avaliable in actions) {
			if (avaliable.id == action_id) {
				SetAction(avaliable);
				return true;
			}
		}
		return false;
	}
	public void SetAction(Action new_action) {
		if (new_action == null) return;
		action = new_action;
		icon.SpriteFrames = action.icon;
	}
	public void PlaySpawn() {
		animator.Play("Spawn");
	}
	private void OnAnimationFinished(StringName animationName) {
		if (animationName == "Spawn") animator.Play("Hover");
	}
	public void UpdateSelection(bool on_hover) {
		if (on_hover) {
			animator.Play("Hover");
			
			if (A_type) cursor.Play("SelectedA");
			else cursor.Play("SelectedB");
	
		} else  {
			animator.Play("Idle");
		}
	}
}
