using Godot;
using System.Collections.Generic;

public partial class GameScene : Node2D {
	[Export] public ImunoBot player;
	[Export] public AnimationPlayer cutscene_manager;
	[Export] public Node map_root;
	[Export] public bool can_save = true;

	[Export] private GameOverMenu gameOverMenu;
	[Export] private Lifebar lifebar;
	[Export] private ActionManagerIcon actionManagerIcon;

	public override void _Ready() {
		player.Connect(
			ImunoBot.SignalName.GameOverRequested,
			Callable.From(gameOverMenu.Open));

		if (SceneManager.ConsumeGameConfigurationRequest()) {
			ConfigureFromSave();
		}
	}

	public void SetHudVisible(bool visible) {
		if (lifebar == null) {
			GD.PrintErr("Não foi possível alterar a HUD: barra de vida não encontrada.");
		} else {
			lifebar.SetHudVisible(visible);
		}

		if (actionManagerIcon == null) {
			GD.PrintErr("Não foi possível alterar a HUD: ícones de ações não encontrados.");
		} else {
			actionManagerIcon.SetHudVisible(visible);
		}
	}
	public void ConfigureFromSave() {
		ImunoBot playerNode = player ?? RoomManager.player as ImunoBot;
		if (playerNode == null) {
			GD.PrintErr("Não foi possível restaurar o jogo: jogador não encontrado.");
			return;
		}

		if (!RoomManager.LoadSavedRoom(DataManager.room, DataManager.last_door_id, DataManager.position)) {
			GD.PrintErr("Não foi possível restaurar o jogo: sala inicial ou salva não encontrada.");
			return;
		}

		playerNode.health.Set(
			DataManager.max_life_points,
			DataManager.life_points,
			DataManager.shield);

		playerNode.action_manager.RestoreActions(DataManager.actions_paths);

		Antibody.SetAntigen(DataManager.antigen_count);
		playerNode.action_manager.RestoreEquippedActions(
			DataManager.equiped_main_action_path,
			DataManager.equiped_alt_action_path,
			DataManager.equiped_move_action_path);
		playerNode.ResetRuntimeState();
	}
	public bool SaveProgress() {
		ImunoBot playerNode = player ?? RoomManager.player as ImunoBot;
		if (playerNode == null) {
			GD.PrintErr("Não foi possível salvar o jogo: jogador não encontrado.");
			return false;
		}

		DataManager.UpdatePlayer(
			playerNode.health.max_life_points,
			playerNode.health.life_points,
			playerNode.health.shield);
		DataManager.UpdateActions(
			playerNode.action_manager.actions_paths,
			Antibody.antigen_count);
		DataManager.UpdateEquiped(
			playerNode.action_manager.main_action?.SceneFilePath ?? "",
			playerNode.action_manager.alt_action?.SceneFilePath ?? "",
			playerNode.action_manager.move_action?.SceneFilePath ?? "");
		DataManager.UpdateMap(
			RoomManager.current_room?.SceneFilePath ?? DataManager.room,
			RoomManager.last_door ?? DataManager.last_door_id,
			playerNode.GlobalPosition);
		return true;
	}
}
