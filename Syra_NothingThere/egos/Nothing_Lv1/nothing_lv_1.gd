extends Node

func _ready():
	# 等待下一帧完全渲染
	await get_tree().process_frame
	# 如果你想截图，可在此处添加截图代码
	# var img = get_viewport().get_texture().get_image()
	# img.save_png("user://frame.png")
	
	# 运行一帧后退出
	get_tree().quit()
