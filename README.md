# LIGHTKEEPER

- **Team:** LIGHTKEEPER project team
- **Engine:** Unity 6000.6.8f1, Universal Render Pipeline, C#
- **Platform:** Windows 64-bit

Explore an island, gather resources, fish, and restore the lighthouse to reach the ending.

## Play the Windows build

1. Obtain the course submission build ZIP from the project team.
2. Extract the entire archive to a local folder.
3. Keep `LIGHTKEEPER.exe`, `LIGHTKEEPER_Data`, and the accompanying DLLs and folders together.
4. Run `LIGHTKEEPER.exe` and select **Play** from the main menu.

Unity is not required to run the standalone build. The build archive is distributed separately from this source repository.

## Controls

| Action | Default key |
| --- | --- |
| Move | W A S D |
| Run | Left Shift |
| Interact | E |
| Inventory | I |
| Pause or close a menu | Esc |
| Upgrade lighthouse range | 1, at the lighthouse shop |
| Upgrade lighthouse intensity | 2, at the lighthouse shop |
| Sell all fish | 3, at the lighthouse shop |

Controls can be remapped in the settings. Follow the contextual prompts near resources and fishing spots. After casting, wait for a bite and interact again to catch the fish. Complete both lighthouse upgrade tracks to reach **THE END**. Returning to the main menu resets gameplay progress for the next session.

## Open and build the project

1. Install Unity 6000.6.8f1 with Windows Build Support.
2. Clone this repository and add the `Game` directory to Unity Hub.
3. Import the separately licensed [Stylized Zombie Model + Animations](https://assetstore.unity.com/packages/3d/characters/stylized-zombie-model-animations-314903) package into `Game/Assets/Zombie`. Follow `Game/Assets/_Project/ZombieTests/ZOMBIE_ASSET_SETUP.md` for the required paths. The source package is intentionally excluded from Git.
4. Allow Unity to resolve packages and finish importing. Open `Assets/Scenes/MainMenu.unity`.
5. In Build Profiles, select Windows 64-bit and confirm `MainMenu` precedes `LIGHTKEEPER_Main` in the scene list. Build to a new folder outside `Assets`.

The project uses URP, the Unity Input System and Unity UI. Package versions are recorded in `Game/Packages/manifest.json` and `Game/Packages/packages-lock.json`.

## AI systems

The Zombie Enemy System uses Unity navigation and state-based behavior for patrol and chase. Its day and night component adjusts movement and patrol values using the existing day cycle. The third-party zombie model and animations must be imported as described above.

The locally developed AI Fishing Intelligence prototype uses a trained `FishQuality.onnx` model to assign fish quality and influence selling prices. Its inference scripts, model and package changes are **not included in this repository revision**. They must be added together before the neural fishing feature can be built from a clean clone. The current committed fishing system uses the existing non-neural encounter logic.

## Project structure

- `Game/Assets/Scenes` contains the main menu and gameplay scenes.
- `Game/Assets/_Project/Scripts` contains gameplay, UI, audio and zombie behavior.
- `Game/Assets/_Project/Prefabs` contains project prefabs.
- `Game/Assets/_Project/ZombieTests` contains the isolated zombie test scene and asset setup notes.
- `Game/ProjectSettings` contains Unity project and build settings.

## Assets and credits

The zombie model and animations are from the Unity Asset Store package linked above. Obtain the package under its applicable licence before importing or distributing it. Other artwork and audio are stored under `Game/Assets/_Project` and `Game/Assets/Audio`. Confirm individual source and licence records with the team before public distribution.

OpenAI Codex assisted with implementation, debugging and documentation. AI-assisted scripts include contribution comments where applicable. The course submission should include the shared prompt log, individual team contributions, asset licences and playtest evidence.

## Known limitations

- A clean source clone needs the separate zombie asset package for complete zombie visuals and animation references.
- The neural fishing prototype is not in the committed project revision described above.
- The standalone build should be tested on a separate Windows PC before submission.
