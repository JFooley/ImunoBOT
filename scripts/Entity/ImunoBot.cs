using System.Collections.Generic;
using Godot;

public partial class ImunoBot : Character {
    [Export] public bool player_controll;

    public GroundedMovement movement;
    public ActionManager action_manager;

    private static CapsuleShape2D shape_shell = new CapsuleShape2D() {Height=28f, Radius=11f};
    private static CapsuleShape2D shape_deployed = new CapsuleShape2D() {Height=32f, Radius=11f};

    public override void _Ready() {
        player_controll = true;
        initial_state = "Shell";

        state = GetNode<StateMachine>("StateMachine");
		animator = GetNode<AnimatedSprite2D>("Animator");
        collider = GetNode<CollisionShape2D>("Collider");
        hurtbox = GetNode<Area2D>("Hurtbox");
        movement = GetNode<GroundedMovement>("Behaviours/GroundedMovement");
        health = GetNode<Health>("Behaviours/Health");
        action_manager = GetNode<ActionManager>("Actions");

        health.Connect(Health.SignalName.Damaged, Callable.From(state.OnDamage));
        movement.Connect(GroundedMovement.SignalName.OnGround, Callable.From(state.OnGround));
        animator.Connect(AnimatedSprite2D.SignalName.AnimationFinished, Callable.From(state.OnAnimationFinished));
        hurtbox.Connect(Area2D.SignalName.AreaEntered, Callable.From<Area2D>(state.OnLogicCollision));
        hurtbox.Connect(Area2D.SignalName.BodyEntered, Callable.From<Node2D>(state.OnBodyCollision));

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
    public override void _Process(double delta) {
        UpdateActions();
        
        // DEBUG
        if (Input.IsActionJustPressed("Jump") && this.state.current_state is ImunoBot.Shell) {
            this.movement.gravity = true;
        }
        if (Input.IsActionJustPressed("Interact")) {
            this.health.Damage(1);
        }
        // DEBUG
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
            this.aim.X = this.animator.Scale.X;
        }
    }
    public void UpdateFacing() {
        if (this.aim.X != 0 && this.aim.X != this.animator.Scale.X) {
            this.animator.Scale = new Vector2(Mathf.Sign(this.aim.X), 1);
        }
    }
    public void InvertFacing() {
        this.animator.Scale = new Vector2(-this.animator.Scale.X, 1);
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
            this.action_manager.OnActivation(this.aim, this.Position);
        }
        if (Input.IsActionPressed("ActionA")) {
            this.action_manager.OnHold(this.aim, this.Position);
        }
        if (Input.IsActionJustReleased("ActionA")) {
            this.action_manager.OnRelease(this.aim, this.Position);
        }
    }
    public void AltAction() {
        if (Input.IsActionJustPressed("ActionB")) {
            this.action_manager.OnActivation(this.aim, this.Position, main: false);
        }
        if (Input.IsActionPressed("ActionB")) {
            this.action_manager.OnHold(this.aim, this.Position, main: false);
        }
        if (Input.IsActionJustReleased("ActionB")) {
            this.action_manager.OnRelease(this.aim, this.Position, main: false);
        }
    }
    public void PassiveAction() {
        this.action_manager.PassiveAll(this.aim, this.Position);
    }
    public void Actions() {
        MainAction();
        AltAction();
        PassiveAction();
    }
    public void UpdateActions() {
        if (Input.IsActionJustPressed("ChangeA")) {
            this.action_manager.ChangeAction(ActionManager.ActionSlot.Main);
        }
        if (Input.IsActionJustPressed("ChangeB")) {
            this.action_manager.ChangeAction(ActionManager.ActionSlot.Alt);
        }
    }
    public Vector2 GetInputDirection() {
        return Input.GetVector("Left", "Right", "Up", "Down").Normalized().Sign();
    }

    public class ImunoBotState : State {
        public ImunoBot character;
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

            character.collider.Shape = ImunoBot.shape_shell;
            character.collider.Position = new Vector2(0, 0);

            character.health.invincible = true;
            character.movement.gravity = false;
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
    }
    public class Idle : ImunoBotState {
        public Idle(ImunoBot instance) : base(instance) {}

        public override void Enter() {
            character.animator.Play("Idle");
            character.movement.Stop();
            character.collider.Shape = shape_deployed;
            character.collider.Position = new Vector2(0, 3);
        }
        public override void Update(double delta) {
            character.UpdateAim();

            if (Input.IsActionPressed("Left") || Input.IsActionPressed("Right")) {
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
            character.collider.Shape = ImunoBot.shape_shell;;
            character.collider.Position = new Vector2(0, 0);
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

            character.collider.Position = new Vector2(0, 0);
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

            character.collider.Position = new Vector2(0, 0);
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

        public override void Enter() {
            character.animator.Play("OnWall");
            character.movement.Stop(true);

            character.InvertFacing();
            character.movement.gravity_scaling = 0.3f;

            character.collider.Position = new Vector2(0, 0);
        }
        public override void Update(double delta) {
            character.UpdateAim();

            if (!character.IsOnWallOnly()) {
                character.state.ChangeState("Fall");
                return;
            }

            if (Input.IsActionJustPressed("Jump") && character.GetInputDirection().X != -character.GetWallNormal().X) {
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
            character.movement.gravity_scaling = 1f;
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

            character.collider.Shape = shape_deployed;
            character.collider.Position = new Vector2(0, 3);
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
            character.animator.Play("Dash");
            
            character.collider.Shape = ImunoBot.shape_shell;
            character.collider.Position = new Vector2(0, 3);

            character.movement.gravity = false;
            character.movement.Stop(true);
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
        public Hit(ImunoBot instance) : base(instance) {
            free = false;
        }

        public override void Enter() {
            character.animator.Play("Hit");

            character.health.invincible = true;
            character.Velocity = new Vector2(-200 * character.animator.Scale.X, -200);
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