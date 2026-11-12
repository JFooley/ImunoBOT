using System.Collections.Generic;
using System.Linq;
using Godot;

public partial class ActionManager : Node {
    public Character owner;
    public List<Action> avaliable;

    public Action main_action => avaliable[main_current];
    public Action alt_action => avaliable[alt_current];

    public int main_current;
    public int alt_current;

    [Signal] public delegate void MainActionChangedEventHandler(Action action);
    [Signal] public delegate void AltActionChangedEventHandler(Action action);
    [Signal] public delegate void ActionListChangedEventHandler();

    public enum ActionSlot {Main, Alt}

    public override void _Ready() {
        owner = GetParent<Character>();
        avaliable = GetChildren().OfType<Action>().ToList();

        alt_current = FindFirstValidIndex(ActionSlot.Alt);
        main_current = FindFirstValidIndex(ActionSlot.Main);

        if (main_current >= 0) EmitSignal(SignalName.MainActionChanged, main_action);
        if (alt_current >= 0) EmitSignal(SignalName.AltActionChanged, alt_action);

        SetupActions();
    }

    private void SetupActions() {
       foreach (Action action in avaliable) {
            action.Setup(owner);
        } 
    }
    public void AddAction(Action action) {
        if (action == null || avaliable.Contains(action)) return;

        avaliable.Add(action);
        AddChild(action);

        if (main_current < 0 && CanEquipInSlot(action, ActionSlot.Main)) {
            main_current = avaliable.IndexOf(action);
            EmitSignal(SignalName.MainActionChanged, main_action);
            
        } else if (alt_current < 0 && CanEquipInSlot(action, ActionSlot.Alt)) {
            alt_current = avaliable.IndexOf(action);
            EmitSignal(SignalName.AltActionChanged, alt_action);
        }

        EmitSignal(SignalName.ActionListChanged);
    }
    public bool EquipAction(Action action, ActionSlot slot) {
        if (action == null || !avaliable.Contains(action) || !CanEquipInSlot(action, slot))
            return false;

        int index = avaliable.IndexOf(action);
        ActionSlot otherSlot = slot == ActionSlot.Main ? ActionSlot.Alt : ActionSlot.Main;
        Action otherAction = GetEquippedAction(otherSlot);

        if (otherAction == action) {
            Action currentAction = GetEquippedAction(slot);
            if (currentAction == null || !CanEquipInSlot(currentAction, otherSlot))
                return false;

            int currentIndex = avaliable.IndexOf(currentAction);
            if (slot == ActionSlot.Main) {
                main_current = index;
                alt_current = currentIndex;
            } else {
                alt_current = index;
                main_current = currentIndex;
            }
            EmitSignal(SignalName.MainActionChanged, main_action);
            EmitSignal(SignalName.AltActionChanged, alt_action);
            return true;
        }

        if (!CanEquip(action, slot))
            return false;

        SetEquippedIndex(slot, index);
        return true;
    }
    private void SetEquippedIndex(ActionSlot slot, int index) {
        if (slot == ActionSlot.Main) {
            main_current = index;
            EmitSignal(SignalName.MainActionChanged, main_action);
        } else {
            alt_current = index;
            EmitSignal(SignalName.AltActionChanged, alt_action);
        }
    }
    private bool CanEquipInSlot(Action action, ActionSlot slot) =>
        slot == ActionSlot.Main ? action.main : action.alt;
    private bool CanEquip(Action action, ActionSlot slot) =>
        CanEquipInSlot(action, slot) && GetEquippedAction(slot == ActionSlot.Main ? ActionSlot.Alt : ActionSlot.Main) != action;
    private Action GetEquippedAction(ActionSlot slot) {
        int index = slot == ActionSlot.Main ? main_current : alt_current;
        return index >= 0 && index < avaliable.Count ? avaliable[index] : null;
    }
    public void ChangeAction(ActionSlot slot, int increment = 1) {
        List<Action> valid = avaliable.Where(a => CanEquip(a, slot)).ToList();
        if (!valid.Any()) return;

        Action current = GetEquippedAction(slot);
        int index = valid.IndexOf(current);
        index = (index < 0 ? 0 : index + increment) % valid.Count;
        if (index < 0) index += valid.Count;

        Action next = valid[index];
        Action other = GetEquippedAction(slot == ActionSlot.Main ? ActionSlot.Alt : ActionSlot.Main);

        if (next == other) {
            int start = index;

            do {
                index = (index + increment) % valid.Count;
                if (index < 0) index += valid.Count;
                next = valid[index];
            } while (next == other && index != start);

            if (next == other) return;
        }

        EquipAction(next, slot);
    }
    private int FindFirstValidIndex(ActionSlot slot) {
        return avaliable.FindIndex(a => CanEquip(a, slot));
    }

    public void OnActivation(Vector2 aim, Vector2 position, bool main = true) {
        if (!avaliable.Any()) return;
        if (main && main_current >= 0) main_action.OnActivation(owner, aim, position);
        else if (!main && alt_current >= 0) alt_action.OnActivation(owner, aim, position);
    }
    public void OnHold(Vector2 aim, Vector2 position, bool main = true) {
        if (!avaliable.Any()) return;
        if (main && main_current >= 0) main_action.OnHold(owner, aim, position);
        else if (!main && alt_current >= 0) alt_action.OnHold(owner, aim, position);
    }
    public void OnRelease(Vector2 aim, Vector2 position, bool main = true) {
        if (!avaliable.Any()) return;
        if (main && main_current >= 0) main_action.OnRelease(owner, aim, position);
        else if (!main && alt_current >= 0) alt_action.OnRelease(owner, aim, position);
    }
    public void Passive(Vector2 aim, Vector2 position, bool main = true) {
        if (!avaliable.Any()) return;
        if (main && main_current >= 0) main_action.Passive(owner, aim, position);
        else if (!main && alt_current >= 0) alt_action.Passive(owner, aim, position);
    }
    public void PassiveAll(Vector2 aim, Vector2 position) {
        foreach (Action skill in avaliable) {
            if (skill.passive) {
                skill.Passive(owner, aim, position);
            }
        }
    }
}