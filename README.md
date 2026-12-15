# 3D Endless Runner

A Unity 3D runner prototype that explores automatic forward movement, three-lane movement, jumping, and voice input.

## Gameplay code

- `PlayerMovement.cs` moves the player forward and exposes methods for lane changes and jumping. The slide method currently logs a message.
- `CameraFollow.cs` and `VoiceController.cs` are part of the local prototype source.

## Unity setup

The local project was saved in **Unity 6000.1.15f1**. Once the project source is available in this branch, open the folder containing `Assets/`, `Packages/`, and `ProjectSettings/` in that version of Unity. The saved scene is `Assets/Scenes/SampleScene.unity`.

## Project status

The local scene contains a main camera and directional light. The player, track, and script connections still need to be set up before the scene can demonstrate the runner gameplay.
