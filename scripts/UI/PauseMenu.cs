using Godot;
using System;
using System.Collections.Generic;

public partial class PauseMenu : Control {
	private const double ClickFeedbackDuration = 0.15;

	[Export] private ImunoBot player;
	[Export] private AnimationPlayer animator;

	[ExportGroup("Colors")]
	[Export] private Color text = new Color("2a2946");
	[Export] private Color hover = new Color("dcff00");
	[Export] private Color click = new Color("ffffff");

	[ExportGroup("Options")]
	[Export] private Label resume;
	[Export] private Label save;
	[Export] private Label load;
	[Export] private Label exit;

	private List<List<Label>> options;
	private Selectable<Label> selectable;
	private ActionMenu actionMenu;
	private GameOverMenu gameOverMenu;
	private bool active;
	private double clickFeedbackTime;

	public bool IsActive => active || Visible;

	public override void _Ready() {
		ProcessMode = ProcessModeEnum.Always;
		Visible = false;
		active = false;
		actionMenu = GetParent().GetNodeOrNull<ActionMenu>("ActionMenu");
		gameOverMenu = GetParent().GetNodeOrNull<GameOverMenu>("GameOverMenu");

		options = new List<List<Label>> {
            new List<Label> {resume},
            new List<Label> {save},
            new List<Label> {load},
			new List<Label> {exit}
        };
        selectable = new Selectable<Label>(options);
		UpdateSelectionColors();
	}
	public override void _Process(double delta) { 
		if (gameOverMenu != null && gameOverMenu.IsActive) return;

		if (Input.IsActionJustPressed("Pause")) {
			if (active) {
				GetTree().Paused = false;
				animator.Play("Close");
				active = false;
				SetHudVisible(true);
			} else if (actionMenu == null || !actionMenu.IsActive) {
				GetTree().Paused = true;
				animator.Play("Open");
				active = true;
				SetHudVisible(false);
			}
		}

		if (active) {
			Navigate();

			if (clickFeedbackTime > 0) {
			clickFeedbackTime = Math.Max(0, clickFeedbackTime - delta);
			if (clickFeedbackTime == 0) {
				UpdateSelectionColors();
			}
		}
		}
	}

	private void Navigate() {
		bool cursorChanged = UpdateCursor();

		if (Input.IsActionJustPressed("UI_Back")) {
			selectable.SetCursor(0, 0);
			cursorChanged = true;
		}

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
		if (selectable.Selected == resume) {
			GetTree().Paused = false;
			animator.Play("Close");
			active = false;
			SetHudVisible(true);

		} else if (selectable.Selected == save) {
			GameScene gameScene = GetParent().GetParent<GameScene>();

			if (!gameScene.can_save || !player.IsOnFloor() || !player.health.can_be_damaged) {
				animator.Play("CantSave");
				return;
			}

			if (!gameScene.SaveProgress()) return;

			bool gameSaveStatus = DataManager.SaveToFile();
			if (gameSaveStatus) animator.Play("GameSaved");

		} else if (selectable.Selected == load) {
			var load_status = DataManager.LoadFromFile();
			if (load_status) {
				GetParent().GetParent<GameScene>().ConfigureFromSave();
				animator.Play("GameLoading");
			}

		} else if (selectable.Selected == exit) {
			GetTree().Paused = false;
			GetNode<SceneManager>("/root/SceneManager").LoadMainMenu();
		}
	}

	private void SetHudVisible(bool visible) {
		GetParent().GetParent<GameScene>().SetHudVisible(visible);
	}
}
