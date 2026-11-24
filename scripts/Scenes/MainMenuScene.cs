using Godot;
using System;
using System.Collections.Generic;

public partial class MainMenuScene : Node2D {
	private const double ClickFeedbackDuration = 0.15;

	[ExportGroup("Colors")]
	[Export] private Color text = new Color("2a2946");
	[Export] private Color hover = new Color("bfbf60");
	[Export] private Color click = new Color("ffffff");

	[ExportGroup("Options")]
	[Export] private Label continue_label;
	[Export] private Label newgame_label;

	private List<List<Label>> options;
	private Selectable<Label> selectable;
	private double clickFeedbackTime;

	public override void _Ready() {
		bool hasSaveFile = DataManager.HasSaveFile;
		continue_label.Visible = hasSaveFile;

		if (hasSaveFile) {
			options = new List<List<Label>> {
				new List<Label> {continue_label},
				new List<Label> {newgame_label}
			};
		} else {
			options = new List<List<Label>> {
				new List<Label> {newgame_label}
			};
		}

		selectable = new Selectable<Label>(options);
		UpdateSelectionColors();
	}
	public override void _Process(double delta) {
		Navigate();

		if (clickFeedbackTime > 0) {
			clickFeedbackTime = Math.Max(0, clickFeedbackTime - delta);
			if (clickFeedbackTime == 0) {
				UpdateSelectionColors();
			}
		}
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
		Vector2 direction;
		if (Input.IsActionJustPressed("Left")) {
			direction = Vector2.Left;
		} else if (Input.IsActionJustPressed("Right")) {
			direction = Vector2.Right;
		} else if (Input.IsActionJustPressed("Up")) {
			direction = Vector2.Up;
		} else if (Input.IsActionJustPressed("Down")) {
			direction = Vector2.Down;
		} else {
			return false;
		}

		return selectable.UpdateCursor(direction);
	}
	private void UpdateSelectionColors() {
		foreach (List<Label> row in options) {
			foreach (Label option in row) {
				Color color;
				if (option != selectable.Selected) {
					color = text;
				} else if (clickFeedbackTime > 0) {
					color = click;
				} else {
					color = hover;
				}

				option.LabelSettings.FontColor = color;
			}
		}
	}
	private void SelectOption() {
		SceneManager sceneManager = GetNode<SceneManager>("/root/SceneManager");
		if (selectable.Selected == continue_label) {
			sceneManager.LoadGame();
		} else if (selectable.Selected == newgame_label) {
			sceneManager.StartNewGame();
		}
	}
}
