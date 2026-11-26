using System.Collections.Generic;
using Godot;

public partial class ImunoBot : Character {
    [Export] public bool player_controll;

    [Signal] public delegate void GameOverRequestedEventHandler();

    public GroundedMovement movement;
    public ActionManager action_manager;

    public override void _Ready() {
        player_controll = true;

        team = CharacterTeam.Ally;
        type = CharacterType.Player;
        
        initial_state = "Shell";
        
		animator = GetNode<AnimationPlayer>("AnimationPlayer");
        sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");

        logic_collider = GetNode<Area2D>("AnimatedSprite2D/LogicCollider");

        state = GetNode<StateMachine>("StateMachine");

        movement = GetNode<GroundedMovement>("Behaviours/GroundedMovement");
        health = GetNode<Health>("Behaviours/Health");
        action_manager = GetNode<ActionManager>("Actions");

        health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
        movement.Connect(GroundedMovement.SignalName.OnGround, Callable.From(state.OnGround));
        animator.Connect(AnimationPlayer.SignalName.AnimationFinished, Callable.From<StringName>((_) => state.OnAnimationFinished()));
        
        logic_collider.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        logic_collider.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnPhysicsCollision));

        var states = new Dictionary<string, State>() {
            {"Shell", new Shell(this)},
            {"Spawn", new Spawn(this)},
            {"Death", new Death(this)},
            {"Idle", new Idle(this)},
            {"Steady", new Steady(this)},
            {"OnWall", new OnWall(this)},
            {"Jump", new Jump(this)},
            {"WallJump", new WallJump(this)},
            {"Fall", new Fall(this)},
            {"Walk", new Walk(this)},
            {"Dash", new Dash(this)},
            {"Hit", new Hit(this)}
        };
        state.SetStates(initial_state, states);
    }

    public void ResetRuntimeState() {
        Velocity = Vector2.Zero;
        Rotation = 0;
        sprite.Rotation = 0;
        sprite.Scale = Vector2.One;
        aim = Vector2.Right;
        movement.was_on_floor = false;
        movement.last_safe_position = GlobalPosition;
        health.invencibility = 0;
        action_manager.ResetRuntimeState();
        state.ChangeState(initial_state);
    }
    public void RequestGameOver() {
        EmitSignal(SignalName.GameOverRequested);
    }
    public void UpdateAim(bool absolute = false) {
        if (absolute) {
            this.aim = Input.GetVector("Left", "Right", "Up", "Down").Normalized();

        } else {
            this.aim = new Vector2(0, 0);

            if (Input.IsActionPressed("Left")) {
                this.aim.X = -1;
            } else if (Input.IsActionPressed("Right")) {
                this.aim.X = 1;
            }

            if (Input.IsActionPressed("Up")) {
                this.aim.Y = -1;
            } else if (Input.IsActionPressed("Down")) {
                this.aim.Y = 1;
            }
        }

        if (this.aim.Length() == 0) {
            this.aim.X = this.sprite.Scale.X;
        }
    }
    public void UpdateFacing() {
        if (this.aim.X != 0 && this.aim.X != this.sprite.Scale.X) {
            this.sprite.Scale = new Vector2(Mathf.Sign(this.aim.X), 1);
        }
    }
    public void InvertFacing() {
        this.sprite.Scale = new Vector2(-this.sprite.Scale.X, 1);
    }
    public void Move(double delta = 1, bool stop = true) {
        if (Input.IsActionPressed("Left") && !Input.IsActionPressed("Right")) {
            this.movement.Move(-1);
        } else if (!Input.IsActionPressed("Left") && Input.IsActionPressed("Right")) {
            this.movement.Move(+1);
        } else if (stop) {
            this.movement.FrictionStop(0.1f, delta);
        }
    }
    public void Brake(double delta, float factor = 0.01f) {
        this.movement.FrictionStop(factor, delta);
    }
    public void MainAction() {
        if (Input.IsActionJustPressed("ActionA")) {
            this.action_manager.OnActivation(this.aim, this.Position, ActionManager.ActionSlot.Main);
        }
        if (Input.IsActionPressed("ActionA")) {
            this.action_manager.OnHold(this.aim, this.Position, ActionManager.ActionSlot.Main);
        }
        if (Input.IsActionJustReleased("ActionA")) {
            this.action_manager.OnRelease(this.aim, this.Position, ActionManager.ActionSlot.Main);
        }
    }
    public void AltAction() {
        if (Input.IsActionJustPressed("ActionB")) {
            this.action_manager.OnActivation(this.aim, this.Position, ActionManager.ActionSlot.Alt);
        }
        if (Input.IsActionPressed("ActionB")) {
            this.action_manager.OnHold(this.aim, this.Position, ActionManager.ActionSlot.Alt);
        }
        if (Input.IsActionJustReleased("ActionB")) {
            this.action_manager.OnRelease(this.aim, this.Position, ActionManager.ActionSlot.Alt);
        }
    }
    public void MoveAction() {
        if (Input.IsActionJustPressed("Dash")) {
            this.action_manager.OnActivation(this.aim, this.Position, ActionManager.ActionSlot.Move);
        }
        if (Input.IsActionPressed("Dash")) {
            this.action_manager.OnHold(this.aim, this.Position, ActionManager.ActionSlot.Move);
        }
        if (Input.IsActionJustReleased("Dash")) {
            this.action_manager.OnRelease(this.aim, this.Position, ActionManager.ActionSlot.Move);
        }
    }
    public void PassiveAction() {
        this.action_manager.PassiveAll(this.aim, this.Position);
    }
    public void Actions() {
        MainAction();
        AltAction();
        MoveAction();
        PassiveAction();
    }
    public Vector2 GetInputDirection() {
        return Input.GetVector("Left", "Right", "Up", "Down").Normalized().Sign();
    }

    public class ImunoBotState : State {
        public static ImunoBot character;
        public ImunoBotState(ImunoBot instance) {
            character = instance;
        }
    }
    // States
    public class Shell : ImunoBotState {
        public Shell(ImunoBot instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            character.animator.Play("Shell");
            character.health.invincible = true;
            character.movement.gravity = false;
            character.state.ChangeState("Spawn");
        }
        public override void Exit() {
            character.health.invincible = false;
            character.movement.gravity = true;
        }
        public override void OnGround() {
            character.state.ChangeState("Spawn");
        }
    }
    public class Spawn : ImunoBotState {
        public Spawn(ImunoBot instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            character.animator.Play("Spawn");

            character.health.invincible = true;
            character.movement.gravity = false;
        }
        public override void Exit() {
            character.health.invincible = false;
            character.movement.gravity = true;
        }
        public override void OnAnimationFinished() {
            character.state.ChangeState("Idle");
        }
        
    }
    public class Death : ImunoBotState {
        public Death(ImunoBot instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            character.animator.Play("Death");
            character.movement.Stop();
        }
        public override void Update(double delta) {
            character.Brake(delta);
        }
    }
    public class Idle : ImunoBotState {
        public Idle(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Idle");
            character.movement.Stop();
        }
        public override void Update(double delta) {
            character.UpdateAim();
            character.Brake(delta);

            if ((Input.IsActionPressed("Left") && !Input.IsActionPressed("Right")) || (Input.IsActionPressed("Right") && !Input.IsActionPressed("Left"))) {
                character.state.ChangeState("Walk");
                return;
            }

            if (Input.IsActionJustPressed("Jump")) {
                character.state.ChangeState("Jump");
                return;
            }

            if (Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Steady");
                return;
            }

            if (!character.IsOnFloor()) {
                character.state.ChangeState("Fall");
                return;
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
    }
    public class Steady : ImunoBotState {
        public Steady(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Aim");
        }
        public override void Update(double delta) {
            character.UpdateAim(absolute: true);
            character.UpdateFacing();
            character.Brake(delta);

            if (!Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Idle");
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
    }
    public class Jump : ImunoBotState {
        public Jump(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Jump");
            character.movement.Jump();
        }
        public override void Update(double delta) {
            character.UpdateAim();
            character.UpdateFacing();
            character.Move(delta);

            if (character.Velocity.Y >= 0) {
                character.state.ChangeState("Fall");
                return;
            }

            if (!Input.IsActionPressed("Jump")) {
                character.state.ChangeState("Fall");
                character.movement.CutJump();
                return;
            }

            if (Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Steady");
                return;
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
        public override void OnGround() {
            character.state.ChangeState("Idle");
        }
    }
    public class WallJump : ImunoBotState {
        public WallJump(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Jump");
            character.movement.ForwardJump(character.facing);
        }
        public override void Update(double delta) {
            character.UpdateAim();

            if (character.Velocity.Y >= 0) {
                character.state.ChangeState("Fall");
                return;
            }

            if (!Input.IsActionPressed("Jump")) {
                character.state.ChangeState("Fall");
                character.movement.CutJump();
                return;
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
        public override void OnGround() {
            character.state.ChangeState("Idle");
        }
    }
    public class OnWall : ImunoBotState {
        public OnWall(ImunoBot instance) : base(instance) {}
        private float terminal_speed_stored;

        public override void Enter() {
            character.animator.Play("OnWall");
            character.movement.Stop(true);

            character.SetFacing(character.GetWallNormal());
            terminal_speed_stored = character.movement.air_terminal_speed;
            character.movement.air_terminal_speed = terminal_speed_stored * 0.25f;
        }
        public override void Update(double delta) {
            character.UpdateAim();

            if (!character.IsOnWall()) {
                character.state.ChangeState("Fall");
                return;
            }

            if (Input.IsActionJustPressed("Jump") && character.GetInputDirection().X != -character.facing) {
                character.state.ChangeState("WallJump");
                return;
            }

            if (Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Steady");
                return;
            }

            character.Actions();
        }
        public override void Exit() {
            character.movement.air_terminal_speed = terminal_speed_stored;
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
        public override void OnGround() {
            character.state.ChangeState("Idle");
        }
    }
    public class Fall : ImunoBotState {
        public Fall(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Fall");
        }
        public override void Update(double delta) {
            character.UpdateAim();
            character.UpdateFacing();
            character.Move(delta);

            if (character.IsOnWallOnly() && character.GetInputDirection().X == -character.GetWallNormal().X) {
                character.state.ChangeState("OnWall");
                return;
            }

            if (Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Steady");
                return;
            }

            if (character.IsOnFloor()) {
                character.state.ChangeState("Idle");
                return;
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
        public override void OnGround() {
            character.state.ChangeState("Idle");
        }
    }
    public class Walk : ImunoBotState {
        public Walk(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Walk");
        }
        public override void Update(double delta) {
            character.UpdateAim();
            character.UpdateFacing();
            character.Move(delta);

            if (!Input.IsActionPressed("Left") && !Input.IsActionPressed("Right")) {
                character.state.ChangeState("Idle");
                return;
            }

            if (Input.IsActionJustPressed("Jump")) {
                character.state.ChangeState("Jump");
                return;
            }

            if (Input.IsActionPressed("Aim")) {
                character.state.ChangeState("Steady");
                return;
            }

            if (!character.IsOnFloor()) {
                character.state.ChangeState("Fall");
                return;
            }

            character.Actions();
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
    }
    public class Dash : ImunoBotState {
        public Dash(ImunoBot instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            if (character.state.last_state is Steady || character.aim.X == 0) {
                character.animator.Play("DashVertical");
            } else {
                character.animator.Play("Dash");
            }

            character.movement.gravity = false;
        }
        public override void Exit() {
            character.movement.gravity = true;
            character.movement.Stop(true);
        }
        public override void Finish() {
            if (character.IsOnFloor()) {
                character.state.ChangeState("Idle");
            } else {
                character.state.ChangeState("Fall");
            } 
        }
        public override void OnDamage() {
            character.state.ChangeState("Hit");
        }
    }
    public class Hit : ImunoBotState {
        public Hit(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Hit");
            character.health.invincible = true;
        }
        public override void Update(double delta) {
            character.Brake(delta);
        }
        public override void Exit() {
            character.health.invincible = false;
        }
        public override void OnAnimationFinished() {
            if (character.health.dead) {
                character.state.ChangeState("Death");
            } else if (character.IsOnFloor()) {
                character.state.ChangeState("Idle");
            } else {
                character.state.ChangeState("Fall");
            } 
        }
    }

}