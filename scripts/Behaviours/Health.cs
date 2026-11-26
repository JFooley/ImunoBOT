using System;
using Godot;

public partial class Health : Node {
	public const int MaximumLifePoints = 30;

	[Export] public int max_life_points = 1;
	[Export] public int life_points = 1;
	[Export] public int shield = 0;

	[Export] public float damage_scale = 1.0f;
	[Export] public float shield_damage_scale = 1.0f;

	[Export] public bool invincible = false;
	[Export] public double invencibility_time = 0.5f;
	[Export] public double invencibility = 0f;

	public bool dead => life_points <= 0 && shield <= 0;
	public bool cant_be_damaged => invincible || invencibility > 0 || dead;

	[Signal] public delegate void DamagedEventHandler();
	[Signal] public delegate void HealedEventHandler();
	[Signal] public delegate void DeadEventHandler();

    public override void _Process(double delta) {
        if (invencibility > 0) {
			invencibility -= delta;
		}
    }

	public void Set(int max_health, int start_health, int shield = 0, float damage_scale = 1.0f, float shield_damage_scale = 1.0f) {
		this.max_life_points = max_health;
		this.life_points = start_health;
		this.shield = shield;
		this.damage_scale = damage_scale;
		this.shield_damage_scale = shield_damage_scale;
		EmitSignal(SignalName.Healed);
	}
	public void Reset() {
		Heal(max_life_points);
	}
	public bool IncreaseMaxLife() {
		if (max_life_points >= MaximumLifePoints) return false;

		max_life_points++;
		life_points = max_life_points;
		EmitSignal(SignalName.Healed);
		return true;
	}
	public void HealToMaximum() {
		life_points = max_life_points;
		EmitSignal(SignalName.Healed);
	}
	public bool Damage(float value, float scale = 1.0f, float shield_scale = 1.0f) {
		if (cant_be_damaged) return false;

		if (this.shield > 0) {
			value = value * this.shield_damage_scale * shield_scale;
			this.shield = (int) Mathf.Max(this.shield - value, 0);
		} else {
			value = value * this.damage_scale * scale;
			this.life_points = (int) Mathf.Max(this.life_points - value, 0);
		}

		invencibility = invencibility_time;

		EmitSignal(SignalName.Damaged);
		if (dead) EmitSignal(SignalName.Dead);
		return true;
	}
	public void Heal(float value = 0, float shield_value = 0) {
		this.life_points = (int) Mathf.Max(this.life_points + value, this.max_life_points);
		this.shield = (int) Mathf.Min(shield_value, this.max_life_points - this.life_points);
		
		EmitSignal(SignalName.Healed);
	}
}
