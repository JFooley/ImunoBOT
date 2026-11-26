using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Godot;

public partial class DataManager : Node {
	private const string SavePath = "user://savegame.json";
	private const int SaveVersion = 2;
	private const string StartingRoomPath = "res://scenes/map/BaseRoom.tscn";
	private static readonly Vector2 StartingPlayerPosition = new(490, 190);

	// Game Data
	public static float resolution;
	public static int window_mode;
	public static bool vsync;

	// Flags
	public static HashSet<string> flags = new();
	public static HashSet<int> cleared_rooms = new();

	// Player data
	public static int max_life_points;
	public static int life_points;
	public static int shield;
	public static string equiped_main_action_path = "";
	public static string equiped_alt_action_path = "";
	public static string equiped_move_action_path = "";

	// Actions Data
	public static List<string> actions_paths = new();
	public static Dictionary<Entity.CharacterType, int> antigen_count = new();

	// Map data
	public static string room = "";
	public static string last_door_id = "";
	public static Vector2 position;

	public static bool HasSaveFile => FileAccess.FileExists(SavePath);

	public static bool CheckFlag(string flag) {
		return flags.Contains(flag);
	}
	public static void SetFlag(string flag) {
		flags.Add(flag);
	}

	public static void InitializeNewGame() {
		flags = new HashSet<string>();
		cleared_rooms = new HashSet<int>();
		max_life_points = 4;
		life_points = 4;
		shield = 0;
		equiped_main_action_path = "";
		equiped_alt_action_path = "";
		equiped_move_action_path = "";
		actions_paths = new List<string> {
			"res://scenes/actions/surfactant_action.tscn"
		};
		antigen_count = new Dictionary<Entity.CharacterType, int>();
		room = StartingRoomPath;
		last_door_id = "";
		position = StartingPlayerPosition;
	}

	public static void UpdatePlayer(int max_life_points, int life_points, int shield) {
		DataManager.max_life_points = max_life_points;
		DataManager.life_points = life_points;
		DataManager.shield = shield;
	}
	public static void UpdateActions(List<string> actions_paths, Dictionary<Entity.CharacterType, int> antigen_count) {
		DataManager.actions_paths = actions_paths;
		DataManager.antigen_count = antigen_count;
	}
	public static void UpdateEquiped(string equiped_main_action_path, string equiped_alt_action_path, string equiped_move_action_path) {
		DataManager.equiped_main_action_path = equiped_main_action_path;
		DataManager.equiped_alt_action_path = equiped_alt_action_path;
		DataManager.equiped_move_action_path = equiped_move_action_path;
	}
	public static void UpdateMap(string room, string last_door_id, Vector2 position) {
		DataManager.room = room;
		DataManager.last_door_id = last_door_id;
		DataManager.position = position;
	}

	public static bool SaveToFile() {
		var saveData = new SaveGameData {
			Version = SaveVersion,
			Flags = new List<string>(flags ?? new HashSet<string>()),
			ClearedRooms = new List<int>(cleared_rooms ?? new HashSet<int>()),
			MaxLifePoints = max_life_points,
			LifePoints = life_points,
			Shield = shield,
			EquipedMainActionPath = equiped_main_action_path,
			EquipedAltActionPath = equiped_alt_action_path,
			EquipedMoveActionPath = equiped_move_action_path,
			ActionsPaths = new List<string>(actions_paths ?? new List<string>()),
			AntigenCount = new Dictionary<Entity.CharacterType, int>(
				antigen_count ?? new Dictionary<Entity.CharacterType, int>()),
			Room = room,
			LastDoorId = last_door_id,
			Position = new SavedPosition { X = position.X, Y = position.Y }
		};

		using FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Write);
		if (file == null) {
			GD.PrintErr($"Não foi possível abrir o arquivo de save: {FileAccess.GetOpenError()}");
			return false;
		}

		file.StoreString(JsonSerializer.Serialize(saveData, new JsonSerializerOptions {
			WriteIndented = true
		}));
		if (file.GetError() != Error.Ok) {
			GD.PrintErr($"Não foi possível escrever o arquivo de save: {file.GetError()}");
			return false;
		}

		return true;
	}
	public static bool LoadFromFile() {
		if (!FileAccess.FileExists(SavePath)) {
			return false;
		}

		using FileAccess file = FileAccess.Open(SavePath, FileAccess.ModeFlags.Read);
		if (file == null) {
			GD.PrintErr($"Não foi possível abrir o arquivo de save: {FileAccess.GetOpenError()}");
			return false;
		}

		SaveGameData saveData;
		try {
			saveData = JsonSerializer.Deserialize<SaveGameData>(file.GetAsText());
		} catch (JsonException exception) {
			GD.PrintErr($"Arquivo de save inválido: {exception.Message}");
			return false;
		}

		if (saveData == null || (saveData.Version != 1 && saveData.Version != SaveVersion) ||
			saveData.Flags == null || saveData.Position == null) {
			GD.PrintErr("Arquivo de save inválido ou incompatível.");
			return false;
		}

		flags = new HashSet<string>(saveData.Flags);
		cleared_rooms = new HashSet<int>(saveData.ClearedRooms ?? new List<int>());
		max_life_points = saveData.MaxLifePoints;
		life_points = saveData.LifePoints;
		shield = saveData.Shield;
		equiped_main_action_path = saveData.EquipedMainActionPath ?? "";
		equiped_alt_action_path = saveData.EquipedAltActionPath ?? "";
		equiped_move_action_path = saveData.EquipedMoveActionPath ?? "";
		if (saveData.Version == 1) {
			actions_paths = saveData.ActionsIds?.ConvertAll(ActionPathForLegacyId)
				.Where(path => !string.IsNullOrEmpty(path)).ToList() ?? new();
			equiped_main_action_path = ActionPathForLegacyId(saveData.EquipedMainAction);
			equiped_alt_action_path = ActionPathForLegacyId(saveData.EquipedAltAction);
			equiped_move_action_path = ActionPathForLegacyId(saveData.EquipedMoveAction);
		} else {
			actions_paths = saveData.ActionsPaths ?? new();
		}
		antigen_count = saveData.AntigenCount ?? new Dictionary<Entity.CharacterType, int>();
		room = string.IsNullOrEmpty(saveData.Room) ? StartingRoomPath : saveData.Room;
		last_door_id = saveData.LastDoorId;
		position = string.IsNullOrEmpty(saveData.Room)
			? StartingPlayerPosition
			: new Vector2(saveData.Position.X, saveData.Position.Y);
		return true;
	}

	public sealed class SaveGameData {
		public int Version { get; set; }
		public List<string> Flags { get; set; }
		public List<int> ClearedRooms { get; set; }
		public int MaxLifePoints { get; set; }
		public int LifePoints { get; set; }
		public int Shield { get; set; }
		public string EquipedMainActionPath { get; set; } = "";
		public string EquipedAltActionPath { get; set; } = "";
		public string EquipedMoveActionPath { get; set; } = "";
		public List<string> ActionsPaths { get; set; } = new();
		public int EquipedMainAction { get; set; } = -1;
		public int EquipedAltAction { get; set; } = -1;
		public int EquipedMoveAction { get; set; } = -1;
		public List<string> ActionsIds { get; set; }
		public Dictionary<Entity.CharacterType, int> AntigenCount { get; set; }
		public string Room { get; set; }
		public string LastDoorId { get; set; }
		public SavedPosition Position { get; set; }
	}
	public sealed class SavedPosition {
		public float X { get; set; }
		public float Y { get; set; }
	}

	private static string ActionPathForLegacyId(string id) {
		return int.TryParse(id, out int actionId)
			? ActionPathForLegacyId(actionId)
			: "";
	}

	private static string ActionPathForLegacyId(int actionId) {
		return ActionPathForId(actionId);
	}

	public static string ActionPathForId(int actionId) {
		return actionId switch {
			0 => "res://scenes/actions/stem_action.tscn",
			1 => "res://scenes/actions/myeloid_action.tscn",
			2 => "res://scenes/actions/lymphoid_action.tscn",
			3 => "res://scenes/actions/neutrophil_action.tscn",
			4 => "res://scenes/actions/macrophage_action.tscn",
			5 => "res://scenes/actions/eosinophils_action.tscn",
			6 => "res://scenes/actions/lymphocyte_T_action.tscn",
			7 => "res://scenes/actions/nk_action.tscn",
			8 => "res://scenes/actions/lymphocyte_b_action.tscn",
			10 => "res://scenes/actions/surfactant_action.tscn",
			11 => "res://scenes/actions/flagellar_action.tscn",
			_ => ""
		};
	}
}
