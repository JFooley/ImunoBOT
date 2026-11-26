using System;
using System.Collections.Generic;
using Godot;

public partial class ActionMenu : Control {
    [Export] public ImunoBot player;
    [Export] public AnimationPlayer animator;

    [ExportGroup("Icons")]
    [Export] public AnimatedSprite2D main_action_icon;
    [Export] public AnimatedSprite2D alt_action_icon;
    [Export] public AnimatedSprite2D move_action_icon;


    [ExportGroup("Action Info")]
    [Export] private AnimatedSprite2D icon;
    [Export] private Label title;
    [Export] private Label info;
    [Export] private RichTextLabel description;


    [ExportGroup("Action Icons")]
    [Export] private ActionMenuIcon stem0;
    [Export] private ActionMenuIcon stem1;
    [Export] private ActionMenuIcon stem2;
    [Export] private ActionMenuIcon mie0;
    [Export] private ActionMenuIcon mie1;
    [Export] private ActionMenuIcon mie2;
    [Export] private ActionMenuIcon lymp0;
    [Export] private ActionMenuIcon lymp1;
    [Export] private ActionMenuIcon lymp2;
    [Export] private ActionMenuIcon other0;
    [Export] private ActionMenuIcon other1;
    [Export] private ActionMenuIcon other2;
    [Export] private ActionMenuIcon other3;
    private List<List<ActionMenuIcon>> actions;
    private Selectable<ActionMenuIcon> selectable;

    public Action selected_action;
    private PauseMenu pauseMenu;
    private GameOverMenu gameOverMenu;
    private bool active;

    public bool IsActive => active || Visible;

    public void OpenForAction(int actionId) {
        if (gameOverMenu != null && gameOverMenu.IsActive) return;

        PopulateInventory();

        for (int row = 0; row < actions.Count; row++) {
            for (int column = 0; column < actions[row].Count; column++) {
                ActionMenuIcon actionIcon = actions[row][column];
                if (actionIcon.action == null || actionIcon.action.id != actionId) continue;

                if (!active) {
                    GetTree().Paused = true;
                    animator.Play("Open");
                    active = true;
                    SetHudVisible(false);
                }

                selectable.SetCursor(column, row);
                selected_action = selectable.Selected.action;
                UpdateIcons();
                UpdateActionInfo();
                UpdateEquiped();
                actionIcon.PlaySpawn();
                return;
            }
        }

        GD.PrintErr($"Ícone da action {actionId} não encontrado no inventário.");
    }

    public override void _Ready() {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;
        active = false;
        pauseMenu = GetParent().GetNodeOrNull<PauseMenu>("PauseMenu");
        gameOverMenu = GetParent().GetNodeOrNull<GameOverMenu>("GameOverMenu");

        actions = new List<List<ActionMenuIcon>> {
            new List<ActionMenuIcon> {stem1, stem0, stem2},
            new List<ActionMenuIcon> {mie0, mie1, mie2, lymp0, lymp1, lymp2},
            new List<ActionMenuIcon> {other0, other1, other2, other3}
        };
        selectable = new Selectable<ActionMenuIcon>(actions);

        ClearActionInfo();
        PopulateInventory();

        player.action_manager.Connect(ActionManager.SignalName.ActionListChanged, Callable.From(PopulateInventory));
    }
    public override void _Process(double delta) {
        if (gameOverMenu != null && gameOverMenu.IsActive) return;

        if (Input.IsActionJustPressed("Inventory")) {
            if (active) {
                GetTree().Paused = false;
                animator.Play("Close");
                active = false;
                SetHudVisible(true);
            } else if (pauseMenu == null || !pauseMenu.IsActive) {
                GetTree().Paused = true;
                animator.Play("Open");
                active = true;
                SetHudVisible(false);
                UpdateIcons();
                UpdateActionInfo();
                UpdateEquiped();
            }
        }

        if (active) {
            Navigate();
        }
    }

    private void SetHudVisible(bool visible) {
        GetParent().GetParent<GameScene>().SetHudVisible(visible);
    }

    private void PopulateInventory() {
        foreach (List<ActionMenuIcon> actionRow in actions) {
            foreach (ActionMenuIcon icon in actionRow) {
                icon.FindAction(player.action_manager.avaliable);
            }
        }

        selected_action = selectable.Selected.action;
        UpdateIcons();
        UpdateActionInfo();
        UpdateEquiped();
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

        var cursor_changed = selectable.UpdateCursor(direction);
        selected_action = selectable.Selected.action;
        return cursor_changed;
    }
    private void UpdateIcons() {
        for (int row = 0; row < actions.Count; row++) {
            for (int column = 0; column < actions[row].Count; column++) {
                actions[row][column].UpdateSelection(selectable.cursor.Y == row && selectable.cursor.X == column);
            }
        }
    }
    private void UpdateActionInfo() {
        if (selected_action == null) {
            ClearActionInfo();
            return;
        }
        var action = selected_action;

        icon.SpriteFrames = action?.icon;
        title.Text = action?.name;
        info.Text = action?.info;
        description.Text = action?.description;
    }
    private void ClearActionInfo() {
        icon.SpriteFrames = null;
        title.Text = string.Empty;
        info.Text = string.Empty;
        description.Text = string.Empty;
    }
    private void UpdateEquiped() {
        main_action_icon.SpriteFrames = player.action_manager.main_action?.icon;
        alt_action_icon.SpriteFrames = player.action_manager.alt_action?.icon;
        move_action_icon.SpriteFrames = player.action_manager.move_action?.icon;
    }
    private void Navigate() {
        var cursor_changed = UpdateCursor();

        if (cursor_changed) {
            UpdateIcons();
            UpdateActionInfo();
        }

        if (Input.IsActionJustPressed("ActionA")) {
            EquipAction(ActionManager.ActionSlot.Main);
        } else if (Input.IsActionJustPressed("ActionB")) {
            EquipAction(ActionManager.ActionSlot.Alt);
        } else if (Input.IsActionJustPressed("UI_Select")) {
            EquipAction(ActionManager.ActionSlot.Move);
        }
    }
    private void EquipAction(ActionManager.ActionSlot slot) {
        if (selected_action == null) return;
        var action = selected_action;
        
        if (action.main && slot == ActionManager.ActionSlot.Main) {
            player.action_manager.EquipAction(action, ActionManager.ActionSlot.Main);

        } else if (action.alt && slot == ActionManager.ActionSlot.Alt) {
            player.action_manager.EquipAction(action, ActionManager.ActionSlot.Alt);

        } else if (action.move && slot == ActionManager.ActionSlot.Move) {
            player.action_manager.EquipAction(action, ActionManager.ActionSlot.Move);
        }
        
        UpdateEquiped();
    }
}
