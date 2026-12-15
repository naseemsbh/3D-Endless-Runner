# 3D Voice-Controlled Endless Runner

A single-player Unity prototype that explores hands-free gameplay. The player runs forward automatically and uses short English voice commands to change lanes, jump, and, in the planned game, slide past obstacles. The project aims to make runner gameplay more accessible to players who find keyboard or controller input difficult.

## Voice commands

| Say | Prototype behavior |
| --- | --- |
| `left` | Move one lane left when a lane is available. |
| `right` | Move one lane right when a lane is available. |
| `jump` | Apply an upward impulse to the player's Rigidbody when its vertical velocity is near zero. |
| `slide` | Log `Slide!` in the Unity Console. The slide movement is planned. |

## Open the Unity project

1. Clone the repository.

   ```bash
   git clone https://github.com/naseemsbh/3D-Endless-Runner.git
   ```

2. In Unity Hub, add the cloned folder containing `Assets/`, `Packages/`, and `ProjectSettings/`. Open it with **Unity 6000.1.15f1**, the version recorded in [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Open [SampleScene.unity](Assets/Scenes/SampleScene.unity). The saved scene contains a main camera and a directional light. To assemble a test scene, add a ground surface and a player with a collider, a `Rigidbody`, and `PlayerMovement`. Attach `CameraFollow` to the camera and assign its player transform and offset. Add `VoiceController` to an active GameObject and assign the player's `PlayerMovement` component.
4. For voice testing, use Windows with a working default microphone and an English speech recognizer. The prototype uses `System.Speech.Recognition`, which must be available to the Unity project. Unity compilation and microphone recognition still need verification.

## Source code

| Script | Responsibility |
| --- | --- |
| [PlayerMovement.cs](Assets/PlayerMovement.cs) | Automatic forward movement, three-lane movement, Rigidbody jumping, and the slide placeholder. |
| [CameraFollow.cs](Assets/CameraFollow.cs) | Positions the camera relative to the assigned player using a configurable offset. |
| [VoiceController.cs](Assets/VoiceController.cs) | Listens to the default audio device, recognizes a fixed set of keywords, and maps them to player actions. |

## Planned features

- A playable 3D track with dynamically generated obstacles, collision-based game over, and a restart option.
- Live scoring and a gameplay HUD, plus a main menu and a tutorial for the voice controls.
- Slide movement, voice-controlled pause and resume, and audio or visual feedback when a command is recognized.
- Google Cloud Speech-to-Text integration and Android support, both proposed in the requirements.

## Project team

Abin Mohammed, Aryasree Nellithodi, Naseem Sabah, and Mohammed Lahan P S.
