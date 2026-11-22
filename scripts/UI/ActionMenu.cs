using System;
using System.Collections.Generic;
using Godot;

public partial class ActionMenu : Control {
    [Export] public ImunoBot player;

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
    
    private Vector2I cursor = new Vector2I(0, 0);
    public Action selected_action;

    public override void _Ready() {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;

        actions = new List<List<ActionMenuIcon>> {
            new List<ActionMenuIcon> {stem1, stem0, stem2},
            new List<ActionMenuIcon> {mie0, mie1, mie2, lymp0, lymp1, lymp2},
            new List<ActionMenuIcon> {other0, other1, other2, other3}
        };

        PopulateInventory();

        player.action_manager.Connect(ActionManager.SignalName.ActionListChanged, Callable.From(PopulateInventory));
    }
    public override void _Process(double delta) {
        if (Input.IsActionJustPressed("Pause")) {
            Visible = !Visible;
            GetTree().Paused = Visible;

            if (Visible) {
                UpdateIcons();
                UpdateActionInfo();
                UpdateEquiped();
            }
        }

        if (Visible) {
            Navigate();
        }
    }

    private void PopulateInventory() {
        foreach (List<ActionMenuIcon> actionRow in actions) {
            foreach (ActionMenuIcon icon in actionRow) {
                icon.FindAction(player.action_manager.avaliable);
            }
        }

        UpdateIcons();
        UpdateActionInfo();
        UpdateEquiped();
    }
    private bool UpdateCursor() {
        if (Input.IsActionJustPressed("Left")) {
            cursor.X = Mathf.PosMod(cursor.X - 1, actions[cursor.Y].Count);
            selected_action = actions[cursor.Y][cursor.X].action;
            return true;

        } else if (Input.IsActionJustPressed("Right")) {
            cursor.X = Mathf.PosMod(cursor.X + 1, actions[cursor.Y].Count);
            selected_action = actions[cursor.Y][cursor.X].action;
            return true;

        } else if (Input.IsActionJustPressed("Up")) {
            cursor.Y = Mathf.PosMod(cursor.Y - 1, actions.Count);
            cursor.X = Mathf.Clamp(cursor.X, 0, actions[cursor.Y].Count - 1);
            selected_action = actions[cursor.Y][cursor.X].action;
            return true;

        } else if (Input.IsActionJustPressed("Down")) {
            cursor.Y = Mathf.PosMod(cursor.Y + 1, actions.Count);
            cursor.X = Mathf.Clamp(cursor.X, 0, actions[cursor.Y].Count - 1);
            selected_action = actions[cursor.Y][cursor.X].action;
            return true;
        }

        return false;
    }
    private void UpdateIcons() {
        for (int row = 0; row < actions.Count; row++) {
            for (int column = 0; column < actions[row].Count; column++) {
                actions[row][column].UpdateSelection(cursor.Y == row && cursor.X == column);
            }
        }
    }
    private void UpdateActionInfo() {
        if (selected_action == null) return;
        var action = selected_action;

        icon.SpriteFrames = action?.icon;
        title.Text = action?.name;
        info.Text = action?.info;
        description.Text = action?.description;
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
