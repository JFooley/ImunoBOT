using System;
using System.Collections.Generic;
using Godot;

public partial class Sufactant : Action {
    [Export] public float Y_axis_bias = 0.6f;

    [Export] public StateMachine state;
    public string initial_state;

	[Export] public AnimatedSprite2D sprite;
    [Export] public AnimationPlayer animator;
    [Export] public CpuParticles2D particles;
    [Export] public Node2D visual;

    [Export] public Area2D logic_collider;

    [Export] public float damage = 2f;
    [Export] public float shield_damage_scale = 1f;
    [Export] public float push_force = 100f;
    
    public ImunoBot owner;

    private int anim_index = 1;

    public override void _Ready() {
        initial_state = "";

        animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
        logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        logic_collider.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));

        var states = new Dictionary<string, State>() {
            {"Swing", new Swing(this)},
        };
        state.SetStates(initial_state, states);
    }

    public void Attack(Vector2 aim) {
        state.ChangeState("Swing");

        animator.Play("Swing" + anim_index);
        anim_index = anim_index == 1 ? 2 : 1;

        this.Rotation = aim.Angle();
        visual.Scale = new Vector2(aim.Sign().X != 0 ? aim.Sign().X : 1, sprite.Scale.Y);
    }
    public void Thrust(Vector2 aim) {
        state.ChangeState("Swing");

        animator.Play("SwingThrust");

        this.Rotation = aim.Angle();
        visual.Scale = new Vector2(aim.Sign().X != 0 ? aim.Sign().X : 1, sprite.Scale.Y);
    }
    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && state.current_state == null && this.UseIfAvaliable()) {
            var bot = owner as ImunoBot;
            this.owner = bot;

            bot.movement.Stop(true);

            if (bot.state.current_state is ImunoBot.Steady) {
                Thrust(aim);
            } else {
                Attack(aim);
            }
        }
    }

    private class SufactantState : State {
        public Sufactant obj;
        public SufactantState(Sufactant instance) {
            obj = instance;
        }
    }
    // States
    private class Swing : SufactantState {
        public Swing(Sufactant instance) : base(instance) {}

        public override void OnAnimationFinished() {
            obj.state.ClearState();
            obj.animator.Play("RESET");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target) {
                if (target.team != obj.owner.team && !target.health.invincible) {
                    if (target.type is Entity.CharacterType.Fungi or Entity.CharacterType.BacteriaPlus or Entity.CharacterType.BacteriaMinus or Entity.CharacterType.VirusEnv or Entity.CharacterType.Virus) {
                        target.health.Damage(obj.damage, shield_scale: obj.shield_damage_scale);
                    }
                    target.Velocity += obj.push_force / target.weight * (target.GlobalPosition - obj.sprite.GlobalPosition + (target.GlobalPosition - obj.owner.GlobalPosition)).Normalized();
                }
            }
        }
    }
}