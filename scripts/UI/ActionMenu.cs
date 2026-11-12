using System;
using Godot;

public partial class ActionMenu : Control {
    [Export] public ImunoBot player;
    [Export] public PackedScene action_icon_scene;
    [Export] private GridContainer grid;


    [ExportGroup("Main")]
    [Export] public TextureProgressBar main_bar;
    [Export] public AnimatedSprite2D main_action_icon;

    [ExportGroup("Alt")]
    [Export] public TextureProgressBar alt_bar;
    [Export] public AnimatedSprite2D alt_action_icon;


    [ExportGroup("Action Info")]
    [Export] private AnimatedSprite2D icon;
    [Export] private Label title;
    [Export] private Label info;
    [Export] private RichTextLabel description;

    private Action selected_action => player.action_manager.avaliable[selected_action_index];
    private int last_selected_action_index = 0;
    private int selected_action_index = 0;
    private int action_count = 0;

    public override void _Ready() {
        ProcessMode = ProcessModeEnum.Always;
        Visible = false;

        PopulateInventory();

        player.action_manager.Connect(ActionManager.SignalName.ActionListChanged, Callable.From(UpdateInventoryPopulation));
    }
    public override void _Process(double delta) {
        if (Input.IsActionJustPressed("Pause")) {
            Visible = !Visible;
            GetTree().Paused = Visible;

            if (Visible) {
                UpdateActionInfo();
                UpdateSelection();
                UpdateBars();
            }
        }

        if (Visible) {
            Navigate();
        }
    }

    private void ClearInventory() {
        foreach (Node child in grid.GetChildren()) child.QueueFree();
    }
    private void PopulateInventory() {
        foreach (Action action in player.action_manager.avaliable) {
            var new_icon = action_icon_scene.Instantiate<ActionMenuIcon>();
            new_icon.SetAction(action);
            grid.AddChild(new_icon);
            action_count += 1;
        }  

        if (action_count > 0) {
            selected_action_index = 0;
            UpdateSelection();
            UpdateActionInfo();
            UpdateBars();
        }
    }
    public void UpdateInventoryPopulation() {
        ClearInventory();
        PopulateInventory();
    }
    public void UpdateActionInfo() {
        var action = selected_action;

        icon.SpriteFrames = action?.icon;
        title.Text = action?.name;
        info.Text = action?.info;
        description.Text = action?.description;
    }
    private void UpdateSelection() {
        foreach (ActionMenuIcon icon in grid.GetChildren()) {
            icon.SetSelection(icon.GetIndex() == selected_action_index);
        }
    }
    private void UpdateBars() {
        if (player.action_manager.main_action != null) {
            main_action_icon.SpriteFrames = player.action_manager.main_action.icon;
            main_bar.Value = player.action_manager.main_action.current_resource / player.action_manager.main_action.max_resource * 100f;    
        }

        if (player.action_manager.alt_action != null) {
            alt_action_icon.SpriteFrames = player.action_manager.alt_action.icon;
            alt_bar.Value = player.action_manager.alt_action.current_resource / player.action_manager.alt_action.max_resource * 100f;
        }
    }
    private void Navigate() {
        last_selected_action_index = selected_action_index;
        
        if (Input.IsActionJustPressed("Left")) {
            selected_action_index = Math.Max(0, selected_action_index - 1);
        } else if (Input.IsActionJustPressed("Right")) {
            selected_action_index = Math.Min(action_count-1, selected_action_index + 1);
        } else if (Input.IsActionJustPressed("Up")) {
            selected_action_index = Math.Max(0, selected_action_index - 4);
        } else if (Input.IsActionJustPressed("Down")) {
            selected_action_index = Math.Min(action_count-1, selected_action_index + 4);
        }

        if (selected_action_index != last_selected_action_index) {
            UpdateSelection();
            UpdateActionInfo();
        }

        if (Input.IsActionJustPressed("ActionA")) {
            EquipAction(1);
        } else if (Input.IsActionJustPressed("ActionB")) {
            EquipAction(2);
        }
    }
    private void EquipAction(int slot = 0) {
        var icon = grid.GetChild<ActionMenuIcon>(selected_action_index);
        
        if (icon.action.main && slot == 1) {
            player.action_manager.EquipAction(icon.action, ActionManager.ActionSlot.Main);
        } else if (icon.action.alt && slot == 2) {
            player.action_manager.EquipAction(icon.action, ActionManager.ActionSlot.Alt);
        }

        UpdateBars();
    }
}
