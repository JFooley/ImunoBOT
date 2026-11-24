using Godot;
using System;
using System.Collections.Generic;

public partial class GameOverMenu : Control {
	private const double ClickFeedbackDuration = 0.15;

	[Export] ImunoBot player;

	[ExportGroup("Colors")]
	[Export] private Color text = new Color("2a2946");
	[Export] private Color hover = new Color("dcff00");
	[Export] private Color click = new Color("ffffff");

	[ExportGroup("Options")]
	[Export] private Label yes;
	[Export] private Label no;
	[Export] private AnimationPlayer animator;

	private List<List<Label>> options;
	private Selectable<Label> selectable;
	private double clickFeedbackTime;

	public bool IsActive => Visible;

	public override void _Ready() {
		ProcessMode = ProcessModeEnum.Always;
		Visible = false;
		Modulate = Colors.Transparent;
		options = new List<List<Label>> {
			new List<Label> {yes, no}
		};
		selectable = new Selectable<Label>(options);
		UpdateSelectionColors();
	}
	public override void _Process(double delta) {
		if (!Visible) return;

		Navigate();
		if (clickFeedbackTime > 0) {
			clickFeedbackTime = Math.Max(0, clickFeedbackTime - delta);
			if (clickFeedbackTime == 0) {
				UpdateSelectionColors();
			}
		}
	}

	public void Open() {
		Modulate = Colors.Transparent;
		Visible = true;
		GetTree().Paused = true;
		animator.Play("Open");
		UpdateSelectionColors();
	}
	private void Navigate() {
		bool cursorChanged = UpdateCursor();
		if (cursorChanged) {
			clickFeedbackTime = 0;
			UpdateSelectionColors();
		}

		if (Input.IsActionJustPressed("UI_Select")) {
			clickFeedbackTime = ClickFeedbackDuration;
			UpdateSelectionColors();
			SelectOption();
		}
	}
	private bool UpdateCursor() {
		if (Input.IsActionJustPressed("Left")) {
			return selectable.UpdateCursor(Vector2.Left);
		}
		if (Input.IsActionJustPressed("Right")) {
			return selectable.UpdateCursor(Vector2.Right);
		}
		return false;
	}
	private void UpdateSelectionColors() {
		foreach (List<Label> row in options) {
			foreach (Label option in row) {
				if (option != selectable.Selected) {
					option.SelfModulate = text;
				} else if (clickFeedbackTime > 0) {
					option.SelfModulate = click;
				} else {
					option.SelfModulate = hover;
				}
			}
		}
	}
	private void SelectOption() {
		SceneManager sceneManager = GetNode<SceneManager>("/root/SceneManager");
		if (selectable.Selected == yes) {
			sceneManager.LoadGame();
		} else if (selectable.Selected == no) {
			GetTree().Paused = false;
			sceneManager.LoadMainMenu();
		}
	}
}
