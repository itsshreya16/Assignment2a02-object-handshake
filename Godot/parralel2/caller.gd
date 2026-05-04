extends Node

@export var receiver: Node

func _ready():
	print("Hello Friend")

	if receiver != null:
		receiver.OnCalled()
	else:
		print("Receiver not assigned!")
