using System.Collections.Generic;
using System.Linq;
using Godot;
using GodotPlugins.Game;

public partial class ActionManager : Node {
    public Character owner;
    public List<Action> avaliable;
    public List<int> actions_ids => avaliable.Select(action => action.id).ToList();
    public List<string> actions_paths => avaliable
        .Select(action => action.SceneFilePath)
        .Where(path => !string.IsNullOrEmpty(path))
        .ToList();

    public Action main_action => GetEquippedAction(main_current);
    public Action alt_action => GetEquippedAction(alt_current);
    public Action move_action => GetEquippedAction(move_current);

    public int main_current = -1;
    public int alt_current = -1;
    public int move_current = -1;

    [Signal] public delegate void MainActionChangedEventHandler(Action action);
    [Signal] public delegate void AltActionChangedEventHandler(Action action);
    [Signal] public delegate void MoveActionChangedEventHandler(Action action);
    [Signal] public delegate void ActionChangedEventHandler();
    [Signal] public delegate void ActionListChangedEventHandler();

    public enum ActionSlot {Main, Alt, Move}

    public override void _Ready() {
        owner = GetParent<Character>();
        avaliable = GetChildren().OfType<Action>().ToList();

        SetupActions();
    }

    private void SetupActions() {
       foreach (Action action in avaliable) {
            action.Setup(owner);
        } 
    }
    public void ResetRuntimeState() {
        foreach (Action action in avaliable) {
            action.ResetRuntimeState();
        }
    }
    public void AddAction(Action action) {
        if (action == null || avaliable.Contains(action)) return;

        avaliable.Add(action);
        AddChild(action);
        action.Setup(owner);

        EmitSignal(SignalName.ActionListChanged);
    }
    public Action AddAction(string scenePath) {
        if (string.IsNullOrEmpty(scenePath)) return null;

        PackedScene packedScene = GD.Load<PackedScene>(scenePath);
        if (packedScene == null) {
            GD.PrintErr($"Não foi possível carregar a action: {scenePath}");
            return null;
        }

        Action action = packedScene.Instantiate<Action>();
        if (action == null) {
            GD.PrintErr($"A packed scene não contém uma Action: {scenePath}");
            return null;
        }

        AddAction(action);
        return action;
    }
    public void RestoreActions(List<string> actionPaths) {
        foreach (Action action in avaliable.ToArray()) {
            avaliable.Remove(action);
            action.QueueFree();
        }

        foreach (string actionPath in actionPaths ?? new List<string>()) {
            AddAction(actionPath);
        }
    }
    public bool EquipAction(Action action, ActionSlot slot) {
        if (action == null || !avaliable.Contains(action) || !CanEquipInSlot(action, slot)) return false;

        SetEquippedIndex(slot, avaliable.IndexOf(action));

        return true;
    }
    public void RestoreEquippedActions(string mainActionPath, string altActionPath, string moveActionPath) {
        SetEquippedIndex(ActionSlot.Main, -1);
        SetEquippedIndex(ActionSlot.Alt, -1);
        SetEquippedIndex(ActionSlot.Move, -1);

        EquipAction(avaliable.FirstOrDefault(action => action.SceneFilePath == mainActionPath), ActionSlot.Main);
        EquipAction(avaliable.FirstOrDefault(action => action.SceneFilePath == altActionPath), ActionSlot.Alt);
        EquipAction(avaliable.FirstOrDefault(action => action.SceneFilePath == moveActionPath), ActionSlot.Move);
    }
    private Action GetEquippedAction(int index) {
        return index >= 0 && index < avaliable.Count ? avaliable[index] : null;
    }
    private void SetEquippedIndex(ActionSlot slot, int index) {
        int previousMain = main_current;
        int previousAlt = alt_current;
        int previousMove = move_current;

        switch (slot) {
            case ActionSlot.Main:
                if (main_current == index) main_current = -1;
                else main_current = index;
                
                if (alt_current == index) alt_current = -1;
                if (move_current == index) move_current = -1;
                break;

            case ActionSlot.Alt:
                if (alt_current == index) alt_current = -1;
                else alt_current = index;

                if (main_current == index) main_current = -1;
                if (move_current == index) move_current = -1;
                break;

            case ActionSlot.Move:
                if (move_current == index) move_current = -1;
                else move_current = index;

                if (main_current == index) main_current = -1;
                if (alt_current == index) alt_current = -1;
                break;
        }

        if (previousMain != main_current) EmitSignal(SignalName.MainActionChanged, main_action);
        if (previousAlt != alt_current) EmitSignal(SignalName.AltActionChanged, alt_action);
        if (previousMove != move_current) EmitSignal(SignalName.MoveActionChanged, move_action);
    }
    private bool CanEquipInSlot(Action action, ActionSlot slot) {
        switch (slot) {
            case ActionSlot.Main:
                return action.main;
            case ActionSlot.Alt:
                return action.alt;
            case ActionSlot.Move:
                return action.move;
            default:
                return false;
        }
    }

    public void OnActivation(Vector2 aim, Vector2 position, ActionSlot slot) {
        if (!avaliable.Any()) return;

        switch (slot) {
            case ActionSlot.Main:
                if (main_current >= 0) main_action.OnActivation(owner, aim, position);
                break;
            case ActionSlot.Alt:
                if (alt_current >= 0) alt_action.OnActivation(owner, aim, position);
                break;
            case ActionSlot.Move:
                if (move_current >= 0) move_action.OnActivation(owner, aim, position);
                break;
        }
    }
    public void OnHold(Vector2 aim, Vector2 position, ActionSlot slot) {
        if (!avaliable.Any()) return;

        switch (slot) {
            case ActionSlot.Main:
                if (main_current >= 0) main_action.OnHold(owner, aim, position);
                break;
            case ActionSlot.Alt:
                if (alt_current >= 0) alt_action.OnHold(owner, aim, position);
                break;
            case ActionSlot.Move:
                if (move_current >= 0) move_action.OnHold(owner, aim, position);
                break;
        }
    }
    public void OnRelease(Vector2 aim, Vector2 position, ActionSlot slot) {
        if (!avaliable.Any()) return;

        switch (slot) {
            case ActionSlot.Main:
                if (main_current >= 0) main_action.OnRelease(owner, aim, position);
                break;
            case ActionSlot.Alt:
                if (alt_current >= 0) alt_action.OnRelease(owner, aim, position);
                break;
            case ActionSlot.Move:
                if (move_current >= 0) move_action.OnRelease(owner, aim, position);
                break;
        }
    }

    public void PassiveAll(Vector2 aim, Vector2 position) {
        foreach (Action skill in avaliable) {
            if (skill.passive) {
                skill.Passive(owner, aim, position);
            }
        }
    }
}