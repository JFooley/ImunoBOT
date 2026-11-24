using Godot;

public partial class Action : Node2D {
    [Export] public string name;
    [Export] public int id;
    [Export(PropertyHint.MultilineText)] public string info;
    [Export(PropertyHint.MultilineText)] public string description;
    [Export] public SpriteFrames icon;

    [Export] public float resource_cost;
    [Export] public float max_resource;
    public float current_resource;
    
    [Export] public bool on_activation = true;
    [Export] public bool on_hold = false;
    [Export] public bool on_release = false;
    [Export] public bool passive = false;

    [Export] public bool main = true;
    [Export] public bool alt = true;
    [Export] public bool move = false;

    public override void _Process(double delta) {
        this.RechargeResource(delta);
    }

    public virtual void Setup(Character owner) {
        this.current_resource = this.max_resource;
    }
    public virtual void ResetRuntimeState() {
        current_resource = max_resource;
    }

    public virtual void OnActivation(Character owner, Vector2 aim, Vector2 position) {}
    public virtual void OnHold(Character owner, Vector2 aim, Vector2 position) {}
    public virtual void OnRelease(Character owner, Vector2 aim, Vector2 position) {}
    public virtual void Passive(Character owner, Vector2 aim, Vector2 position) {}

    public bool UseIfAvaliable() {
        if (this.current_resource >= this.resource_cost) {
            this.UseResource();
            return true;
        }
        return false;
    }
    public void RechargeResource(double delta) {
        if (this.current_resource < this.max_resource) {
            this.current_resource = Mathf.Min(this.max_resource, this.current_resource + (float) delta);
        }
    }
    public void UseResource() {
        this.current_resource -= this.resource_cost;
    }
}