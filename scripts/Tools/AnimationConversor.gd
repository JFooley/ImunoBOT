
@tool
extends EditorScript


func _run() -> void:
	var scene_root := EditorInterface.get_edited_scene_root()

	if scene_root == null:
		push_error("Nenhuma cena aberta no editor.")
		return

	# Procura os nós recursivamente na cena.
	var sprite := _find_sprite(scene_root)
	var player := _find_animation_player(scene_root)

	if sprite == null or player == null:
		push_error(
			"AnimatedSprite2D ou AnimationPlayer não encontrado. " +
            "Verifique se ambos existem na cena aberta."
		)
		return

	var frames: SpriteFrames = sprite.sprite_frames

	if frames == null:
		push_error("O AnimatedSprite2D não possui SpriteFrames.")
		return

	# O caminho das trilhas deve ser relativo ao Root Node
	# configurado no AnimationPlayer.
	var animation_root := player.get_node_or_null(player.root_node)

	if animation_root == null:
		push_error(
			"O Root Node do AnimationPlayer não foi encontrado: " +
			str(player.root_node)
		)
		return

	if not animation_root.is_ancestor_of(sprite):
		push_error(
			"O AnimatedSprite2D precisa estar dentro do Root Node " +
            "do AnimationPlayer."
		)
		return

	var sprite_path: NodePath = animation_root.get_path_to(sprite)
	var library := AnimationLibrary.new()

	for anim_name in frames.get_animation_names():
		var fps: float = frames.get_animation_speed(anim_name)
		var frame_count: int = frames.get_frame_count(anim_name)

		if fps <= 0.0 or frame_count == 0:
			push_warning("Animação ignorada: " + anim_name)
			continue

		var anim := Animation.new()

		# Trilha que define a animação do AnimatedSprite2D.
		var animation_track := anim.add_track(Animation.TYPE_VALUE)
		anim.track_set_path(
			animation_track,
			NodePath(str(sprite_path) + ":animation")
		)
		anim.value_track_set_update_mode(
			animation_track,
			Animation.UPDATE_DISCRETE
		)

		# Define o nome da animação somente no início.
		anim.track_insert_key(
			animation_track,
			0.0,
			StringName(anim_name)
		)

		# Trilha que controla os frames.
		var frame_track := anim.add_track(Animation.TYPE_VALUE)
		anim.track_set_path(
			frame_track,
			NodePath(str(sprite_path) + ":frame")
		)
		anim.value_track_set_update_mode(
			frame_track,
			Animation.UPDATE_DISCRETE
		)

		var time := 0.0

		for i in range(frame_count):
			anim.track_insert_key(
				frame_track,
				time,
				i
			)

			time += frames.get_frame_duration(anim_name, i) / fps

		anim.length = time

		anim.loop_mode = (
			Animation.LOOP_LINEAR
			if frames.get_animation_loop(anim_name)
			else Animation.LOOP_NONE
		)

		var error := library.add_animation(anim_name, anim)

		if error != OK:
			push_error("Falha ao criar a animação: " + anim_name)
			return

	# Substitui a biblioteca padrão, se já existir.
	# remove_animation_library() retorna void.
	if player.has_animation_library(&""):
		player.remove_animation_library(&"")

	var error := player.add_animation_library(&"", library)

	if error != OK:
		push_error("Falha ao adicionar a biblioteca de animações.")
		return

	# Impede que a reprodução interna do AnimatedSprite2D
	# dispute o controle dos frames com o AnimationPlayer.
	sprite.stop()

	print(
		"Conversão concluída: ",
		library.get_animation_list().size(),
        " animações criadas."
	)
	print("Confira as trilhas e salve a cena manualmente.")


func _find_sprite(node: Node) -> AnimatedSprite2D:
	if node is AnimatedSprite2D:
		return node as AnimatedSprite2D

	for child in node.get_children():
		var result := _find_sprite(child)
		if result != null:
			return result

	return null


func _find_animation_player(node: Node) -> AnimationPlayer:
	if node is AnimationPlayer:
		return node as AnimationPlayer

	for child in node.get_children():
		var result := _find_animation_player(child)
		if result != null:
			return result

	return null
