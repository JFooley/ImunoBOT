using System.Collections.Generic;
using Godot;

public partial class StateMachine : Node {
    private Dictionary<string, State> states = new();
    public State current_state;
    public State last_state;

    [Signal] public delegate void StateChangedEventHandler();

    public void SetStates(string initial_state, Dictionary<string, State> states) {
		this.states = states;
		ChangeState(initial_state);
	}

    public override void _Process(double delta) {
        current_state?.Update(delta);
    }

    public void OnDamage() {
        current_state?.OnDamage();
    }
    public void OnAnimationFinished() {
        current_state?.OnAnimationFinished();
    }
    public void OnGround() {
        current_state?.OnGround();
    }
    public void OnLogicCollision(Area2D area) {
        current_state?.OnLogicCollision(area);
    }
    public void OnPhysicsCollision(Node2D body) {
        current_state?.OnPhysicsCollision(body);
    }
	public void Finish() {
        current_state?.Finish();
    }
    public void ChangeState(string state) {
        if (!states.ContainsKey(state)) return;
        current_state?.Exit();
        last_state = current_state;
        current_state = states[state];
        current_state.Enter();

        EmitSignal(SignalName.StateChanged);
    }
    public void ClearState() {
        current_state?.Exit();
        current_state = null;
        EmitSignal(SignalName.StateChanged);
    }
}

public class State {
    public bool free = true;

    public static Character FindCharacter(Area2D area) {
        for (Node node = area; node != null; node = node.GetParent()) {
            if (node is Character character) {
                return character;
            }
        }

        return null;
    }

    public virtual void Enter() {}
    public virtual void Update(double delta) {}
    public virtual void Exit() {}
    public virtual void Finish() {}

    public virtual void OnDamage() {}
    public virtual void OnAnimationFinished() {}
    public virtual void OnGround() {}
    public virtual void OnLogicCollision(Area2D area) {}
    public virtual void OnPhysicsCollision(Node2D body) {}
}