using System;
using Godot;

public partial class SceneManager : Node {
	private Node current_scene;
	private static bool configureGameOnReady;

	public string main_menu_scene = "res://scenes/MainMenuScene.tscn";
	public string options_scene = "res://scenes/options.tscn";
	public string game_scene = "res://scenes/GameScene.tscn";

	public void LoadMainMenu() {
		ChangeScene(main_menu_scene);
	}
	public void LoadGame() {
		if (!DataManager.LoadFromFile()) {
			GD.PrintErr("Não foi possível continuar: save inexistente ou inválido.");
			return;
		}

		OpenGameScene();
	}
	public void StartNewGame() {
		DataManager.InitializeNewGame();
		if (!DataManager.HasSaveFile && !DataManager.SaveToFile()) {
			GD.PrintErr("Não foi possível iniciar um novo jogo sem criar o save inicial.");
			return;
		}

		OpenGameScene();
	}
	private void OpenGameScene() {
		configureGameOnReady = true;
		ChangeScene(game_scene);
		configureGameOnReady = false;
	}
	public static bool ConsumeGameConfigurationRequest() {
		bool shouldConfigure = configureGameOnReady;
		configureGameOnReady = false;
		return shouldConfigure;
	}
	public void LoadOptions() {
		ChangeScene(options_scene);
	}
	public static T InstantiateEntity<T>(PackedScene packedScene, Action<T> configure) where T : Node {
		if (packedScene == null) {
			GD.PrintErr("Não foi possível instanciar a entidade: cena não definida.");
			return null;
		}

		if (RoomManager.entities == null) {
			GD.PrintErr("Não foi possível instanciar a entidade: container de entidades não encontrado.");
			return null;
		}

		Node instance = packedScene.Instantiate();
		if (instance is not T entity) {
			GD.PrintErr($"Não foi possível instanciar a entidade: a cena não contém {typeof(T).Name}.");
			instance.QueueFree();
			return null;
		}

		configure?.Invoke(entity);
		RoomManager.entities.AddChild(entity);
		return entity;
	}
	private void ChangeScene(string scenePath) {
		if (string.IsNullOrEmpty(scenePath)) {
			GD.PrintErr("Não foi possível trocar de cena: caminho não definido.");
			return;
		}

		PackedScene packedScene = GD.Load<PackedScene>(scenePath);
		if (packedScene == null) {
			GD.PrintErr($"Não foi possível carregar a cena: {scenePath}");
			return;
		}

		Node nextScene = packedScene.Instantiate();
		Node previousScene = current_scene ?? GetTree().CurrentScene;
		GetTree().Paused = false;
		GetTree().Root.AddChild(nextScene);
		GetTree().CurrentScene = nextScene;
		current_scene = nextScene;
		previousScene?.QueueFree();
	}
}
