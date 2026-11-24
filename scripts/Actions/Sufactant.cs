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
    
    Vector2 aim;

    public ImunoBot bot;

    public override void _Ready() {
        initial_state = "";

        animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => {state.OnAnimationFinished();}));
        logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        logic_collider.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));

        var states = new Dictionary<string, State>() {
            {"Swing", new Swing(this)},
            {"Thrust", new Thrust(this)}
        };
        state.SetStates(initial_state, states);
    }

    public override void Setup(Character owner) {
        this.bot = owner as ImunoBot;
    }
    public override void ResetRuntimeState() {
        base.ResetRuntimeState();
        state.ClearState();
        aim = Vector2.Right;
        Rotation = 0;
        Scale = Vector2.One;
        animator.Play("RESET");
    }

    public void UpdateAim() {
        bot.SetAimRotation(this, aim);
    }
    public void AttackSwing(Vector2 aim) {
        this.aim = aim;
        state.ChangeState("Swing");
    }
    public void AttackThrust(Vector2 aim) {
        this.aim = aim;
        state.ChangeState("Thrust");
    }

    public override void OnActivation(Character owner, Vector2 aim, Vector2 position) {
        if (this.on_activation && this.state.current_state is null) {
            if (bot.state.current_state is ImunoBot.Steady) {
                AttackThrust(aim);
            } else {
                AttackSwing(aim);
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
        public string last_animation = "";
        public Swing(Sufactant instance) : base(instance) {}

        public override void Enter() {
            obj.UpdateAim();
            obj.bot.movement.Stop(true);

            if (obj.current_resource >= obj.max_resource) {
                obj.animator.Play("Swing1");

            } else {
                switch (last_animation) {
                    case "Swing1":
                        obj.animator.Play("Swing2");
                        break;
                    case "Swing2":
                        obj.animator.Play("Swing3");
                        break;
                    default:
                        obj.animator.Play("Swing1");
                        break;
                }   
            }

            obj.current_resource = 0;
            last_animation = obj.animator.CurrentAnimation.ToString();
        }
        public override void Update(double delta) {
            obj.current_resource = 0;
        }
        public override void OnAnimationFinished() {
            obj.state.ClearState();
            obj.animator.Play("RESET");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target) {
                if (target.team != obj.bot.team) {
                    if (target.type is Entity.CharacterType.Fungi or Entity.CharacterType.BacteriaPlus or Entity.CharacterType.BacteriaMinus or Entity.CharacterType.VirusEnv or Entity.CharacterType.Virus) {
                        target.health.Damage(obj.damage, shield_scale: obj.shield_damage_scale);
                    }
                    target.Velocity += obj.push_force / target.weight * (target.GlobalPosition - obj.sprite.GlobalPosition + (target.GlobalPosition - obj.bot.GlobalPosition)).Normalized();
                    obj.sprite.Play("Hit");
                }
            }
        }
    }
    private class Thrust : SufactantState {
        public Thrust(Sufactant instance) : base(instance) {}

        public override void Enter() {
            obj.UpdateAim();
            obj.animator.Play("SwingThrust");
        }
        public override void OnAnimationFinished() {
            obj.state.ClearState();
            obj.animator.Play("RESET");
        }
        public override void OnLogicCollision(Area2D area) {
            if (FindCharacter(area) is Character target) {
                if (target.team != obj.bot.team) {
                    if (target.type is Entity.CharacterType.Fungi or Entity.CharacterType.BacteriaPlus or Entity.CharacterType.BacteriaMinus or Entity.CharacterType.VirusEnv or Entity.CharacterType.Virus) {
                        target.health.Damage(obj.damage, shield_scale: obj.shield_damage_scale);
                    }
                    target.Velocity += obj.push_force * 2 / target.weight * (target.GlobalPosition - obj.sprite.GlobalPosition + (target.GlobalPosition - obj.bot.GlobalPosition)).Normalized();
                    obj.sprite.Play("Hit");
                }
            }
        }
    }
}