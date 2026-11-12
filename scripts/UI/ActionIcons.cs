using Godot;

public partial class ActionIcons : Control {
    [Export] public ImunoBot player;

    [ExportGroup("Main")]
    [Export] public TextureProgressBar main_bar;
    [Export] public AnimatedSprite2D main_action_icon;

    [ExportGroup("Alt")]
    [Export] public TextureProgressBar alt_bar;
    [Export] public AnimatedSprite2D alt_action_icon;

    public override void _Ready() {        
        player.action_manager.Connect(ActionManager.SignalName.MainActionChanged, Callable.From<Action>(UpdateMainAction));
        player.action_manager.Connect(ActionManager.SignalName.AltActionChanged, Callable.From<Action>(UpdateAltAction));

        UpdateMainAction(player.action_manager.main_action);
        UpdateAltAction(player.action_manager.alt_action);

        Visible = true;
    }
    public override void _Process(double delta) {
        UpdateResource(player.action_manager, player.action_manager.main_action, main_bar);
        UpdateResource(player.action_manager, player.action_manager.alt_action, alt_bar);

        if (Input.IsActionJustPressed("Pause")) {
			this.Visible = !this.Visible;
		}
    }

    public void SetPlayer(ImunoBot player) {
        this.player = player;
        this._Ready();
    }
    private void UpdateMainAction(Action action) {
        UpdateActionGroup(action, main_action_icon);
    }
    private void UpdateAltAction(Action action) {
        UpdateActionGroup(action, alt_action_icon);
    }
    private void UpdateActionGroup(Action action, AnimatedSprite2D action_icon) {
        action_icon.SpriteFrames = action.icon;
    }
    private void UpdateResource(ActionManager manager, Action action, TextureProgressBar bar) {
        if (manager.avaliable.Count == 0) {
            bar.Value = 0;
            return;
        }

        if (action.current_resource >= action.max_resource) {
            bar.Value = 100;
        } else {
            bar.Value = action.current_resource / action.max_resource * 100f;
        }
    }
}