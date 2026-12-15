# 3D Endless Runner

A Unity 3D runner prototype with code for automatic forward movement, three lanes, jumping, camera follow, and voice commands.

## Open the project

1. Clone or download this branch.
2. In Unity Hub, add the folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. The project was saved in **Unity 6000.1.15f1**.
3. Open `Assets/Scenes/SampleScene.unity` to inspect the saved scene.

## Source files

| File | Behavior |
| --- | --- |
| `Assets/PlayerMovement.cs` | Moves forward automatically and provides methods for lane changes and jumping. The slide method logs a message. |
| `Assets/CameraFollow.cs` | Positions the camera relative to an assigned player transform. |
| `Assets/VoiceController.cs` | Maps the words `left`, `right`, `jump`, and `slide` to player methods using `System.Speech.Recognition`. |

## Current status

The saved scene contains a main camera and directional light. A player, track, obstacles, and script connections still need to be set up for a playable scene. Unity compilation and microphone recognition have yet to be verified.
