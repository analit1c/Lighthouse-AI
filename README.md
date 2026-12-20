# LIGHTKEEPER

*A low-poly island survival and fishing game about exploring a remote island, gathering resources, and restoring its lighthouse.*

## Team

| Full name | Student number | GitHub username | Role |
|---|---|---|---|
| **Dauren Gabdrakhmanov** | **2404040026** | [@analit1c](https://github.com/analit1c) | Solo developer — game design, programming, level design, testing, and audio integration |

LIGHTKEEPER is a solo student project.

## 1. Concept

LIGHTKEEPER is a compact low-poly survival and exploration game set on a remote island with an old lighthouse. The player explores the island, gathers resources, chops trees, fishes from the shore, and manages health, hunger, and stamina.

Fish can be eaten to restore hunger or sold for coins. Wood and coins can be used for lighthouse improvements. The player can also rest beside the campfire, recover survival stats, and continue exploring the island.

The project focuses on a small, playable gameplay loop rather than a large open world.

## 2. Genre, Mood & Visual Direction

- **Genre:** Survival, fishing, exploration, and resource management.
- **Mood:** Calm, atmospheric, isolated, and welcoming, with light survival pressure.
- **Visual direction:** Low-poly 3D island environment, readable shapes, forest paths, coastal areas, a lighthouse, and a campfire.

## 3. Core Gameplay Loop

1. Explore the island and find useful locations.
2. Gather resources and chop trees for wood.
3. Fish from the pier and wait for a bite.
4. Add caught fish to the inventory.
5. Eat fish to restore hunger or sell fish for coins.
6. Use wood and coins to improve the lighthouse beacon.
7. Manage health, hunger, and stamina; rest at the campfire when needed.

## 4. Controls

| Input | Action |
|---|---|
| WASD | Move (default; key bindings can be changed in Controls settings) |
| Shift | Sprint (default; key binding can be changed) |
| E | Interact with nearby objects, start fishing, or reel in a fish |
| Escape | Open/close the pause menu or close the current menu |

The Controls settings allow the player to rebind supported movement and interaction keys. The on-screen interaction prompt explains the current nearby action.

## 5. Current Features

- Main menu and in-game pause menu.
- Audio and video settings.
- Rebindable keyboard controls.
- Low-poly island environment with forest, paths, shoreline, pier, lighthouse, and campfire.
- Player movement, turning, and procedural movement animations.
- Fishing: cast, wait for a bite, and reel in the catch.
- Common and rare fish stored in the fishing inventory.
- Eat or sell fish.
- Resource gathering and tree chopping, including tree fall animation and wood collection.
- Survival systems: health, hunger, and stamina.
- Sprinting consumes stamina; hunger decreases over time.
- Starvation can damage the player.
- Campfire rest that restores health, hunger, and stamina after the rest action is completed.
- Lighthouse beacon upgrades for light range and intensity, purchased with coins and wood.
- Player death and respawning.
- Local progress persistence for inventory, fish, and lighthouse upgrade values using Unity PlayerPrefs.
- Gameplay, UI, player, fishing, music, and environmental audio assets.

## 6. Gameplay Systems

| System | Current implementation |
|---|---|
| Health | Starts at 100 |
| Hunger | Starts at 100 and decreases over time |
| Stamina | Starts at 100; recovers over time and is consumed while sprinting |
| Sprint | Hold the configured sprint key; increases movement speed and uses stamina |
| Starvation | Health decreases when hunger reaches zero |
| Fishing | Wait approximately 3–7 seconds for a bite; interact again to catch |
| Rare fish chance | 1% base chance |
| Fish values | Common fish sell for 2 coins; Tuna for 8; Golden Koi for 15 |
| Campfire rest | 10-second rest; restores 20 health, 25 hunger, and 50 stamina |
| Campfire cooldown | 10 minutes between completed rests |
| Lighthouse upgrades | Separate range and intensity upgrades; each can reach level 5 |
| Upgrade costs | Start at 10 coins and 2 wood per upgrade; costs increase with each level |

These values reflect the current gameplay scripts and may be adjusted during playtesting.

## 7. Audio

The game uses **21 distinct audio clips during gameplay** across ambience, foley, sound effects, and UI feedback. The list below records the clips assigned in the gameplay scene or referenced by active audio scripts, together with their trigger and playback setup.

### Complete In-Game Sound List

| Audio file | Category | Trigger / use | Playback |
|---|---|---|---|
| `muzika.mp3` | Music | Starts when the gameplay scene's GameAudioManager starts | 2D, Music mixer group |
| `veter.mp3` | Ambience | Continuous wind ambience bed, starts with gameplay | 2D, Ambience mixer group |
| `volni.mp3` | Ambience | Continuous ocean ambience emitter in the island scene | 3D, Ambience mixer group |
| `ptichki.mp3` | Ambience | Bird ambience emitters in the island scene | 3D, Ambience mixer group |
| `chaiki.mp3` | Ambience | Seagull ambience emitters in the island scene | 3D, Ambience mixer group |
| `ogon.mp3` | Ambience | Campfire loop while its world AudioSource is active | 3D, Ambience mixer group |
| `udochka  zakid.mp3` | SFX | Player starts fishing at a FishingSpot | 2D gameplay feedback, SFX mixer group |
| `poplavok.mp3` | SFX | Fish bite is detected after the waiting period | 2D gameplay feedback, SFX mixer group |
| `udochka krutitsya.mp3` | SFX | Reel-in sequence after the player catches a fish | 3D, player-attached AudioSource, SFX mixer group |
| `poimal  ribku.mp3` | SFX | Catch confirmation after the reel-in sequence | 2D gameplay feedback, SFX mixer group |
| `shag1.mp3` | Foley | Random ground-footstep variation while walking or running | 3D, player-attached AudioSource, SFX mixer group |
| `shag2.mp3` | Foley | Random ground-footstep variation while walking or running | 3D, player-attached AudioSource, SFX mixer group |
| `shag3.mp3` | Foley | Random ground-footstep variation while walking or running | 3D, player-attached AudioSource, SFX mixer group |
| `shag derevo.mp3` | Foley | Footsteps detected on wooden dock/plank surfaces | 3D, player-attached AudioSource, SFX mixer group |
| `toporik.mp3` | SFX | Each successful axe hit during tree chopping | 3D, tree AudioSource, SFX mixer group |
| `derevo padaet.mp3` | SFX | Tree-fall event after the required chopping hits | 3D, temporary world AudioSource, SFX mixer group |
| `ui1.mp3` | UI | Click on Unity UI buttons, including dynamically created pause/settings buttons | 2D, SFX mixer group |
| `ui2.mp3` | UI | Pause menu opening feedback | 2D, SFX mixer group |
| `monetka.mp3` | UI | Coin-earned / fish-sold feedback | 2D, SFX mixer group |
| `damage.mp3` | SFX | Player takes damage | 2D player feedback, SFX mixer group |
| `smert.mp3` | SFX | Player death | 2D player feedback, SFX mixer group |

### Trigger Types

The project uses multiple event-driven trigger types:

1. **UI interaction:** button click and pause-menu opening events.
2. **Player movement / surface detection:** grounded movement checks trigger footsteps; the clip set changes on wooden surfaces and random ground variations provide sound variation.
3. **World interaction:** axe hits and the completed tree-fall event trigger separate sounds.
4. **Fishing state changes:** casting, the timed bite event, reeling, and the catch event each trigger their corresponding sound.
5. **Player state changes:** damage and death events trigger player feedback sounds.
6. **Ambient emitters:** active world emitters play looping ocean, bird, seagull, and campfire ambience; the wind bed and music start with the gameplay audio manager.

### Audio Mixer and Spatial Setup

The project Audio Mixer is `Game/Assets/Audio/LightkeeperAudioMixer.mixer`. It contains the required **Music**, **SFX**, and **Ambience** groups under Master, with exposed volume parameters. GameAudioManager routes its generated music, effects, footsteps, fishing-reel, UI, and wind sources to their corresponding groups. SpatialAudioEmitter routes world ambience emitters to Ambience; campfire and tree audio sources are assigned to Ambience or SFX respectively when configured/created.

- **2D playback / stereo import:** music, wind ambience bed, UI feedback, and player/fishing feedback sounds.
- **3D playback / mono import:** footsteps, fishing reel, tree chopping/tree fall, and localized environmental ambience. These use distance attenuation. Their Unity AudioImporter settings enable 3D and Force To Mono; 2D assets keep 3D disabled and Force To Mono off.
- **Variation:** ground footsteps randomly select from three assigned clips; wooden surfaces use a separate clip.

The audio settings expose separate volume controls for master volume, music, sound effects, ambience, and UI.

A centralized `UIButtonClickAudio` component automatically connects the UI click sound to Unity UI Buttons in both scene-based and dynamically created menus. It uses the project's original `ui1.mp3` recording and routes playback through the SFX Audio Mixer group.

### Audio Files Included

The following files are present in `Game/Assets/Audio/`. The complete in-game list above distinguishes clips confirmed as assigned/used from any additional files that may be stored in the project.

| Folder | Files |
|---|---|
| Ambience | `chaiki.mp3`, `ptichki.mp3`, `veter.mp3`, `volni.mp3` |
| Environment | `derevo padaet.mp3`, `ogon.mp3`, `toporik.mp3` |
| Fishing | `poimal  ribku.mp3`, `poplavok.mp3`, `udochka  zakid.mp3`, `udochka krutitsya.mp3` |
| Music | `muzika.mp3` |
| Player | `damage.mp3`, `shag derevo.mp3`, `shag1.mp3`, `shag2.mp3`, `shag3.mp3`, `smert.mp3` |
| UI | `monetka.mp3`, `ui1.mp3`, `ui2.mp3` |

### Individual Pixabay Sources

The following individual asset pages are the sources supplied for the project's downloaded sound effects:

| Sound asset | Source |
|---|---|
| Wood Crash | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-wood-crash-103157/) |
| Chopping Wood | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-chopping-wood-435769/) |
| Win | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-win-176035/) |
| Drop Coin | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-drop-coin-384921/) |
| Character Fall Impact | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-character-fall-impact-352287/) |
| Retro Hurt 2 | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-retro-hurt-2-236675/) |
| Funny Comedy Sneaky Music | [Pixabay asset page](https://pixabay.com/sound-effects/musical-funny-comedy-sneaky-music-620907/) |
| Fire Sounds | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-fire-sounds-405444/) |
| Wind Blowing | [Pixabay asset page](https://pixabay.com/sound-effects/nature-wind-blowing-457954/) |
| Fishing Rod Whoosh | [Pixabay asset page](https://pixabay.com/sound-effects/film-special-effects-fishing-rod-whoosh-411640/) |
| Seagulls in Coastal Village | [Pixabay asset page](https://pixabay.com/sound-effects/nature-seagulls-in-coastal-village-486871/) |
| Falling into Icy Water | [Pixabay asset page](https://pixabay.com/sound-effects/nature-falling-into-icy-water-456373/) |
| Spinning Reel | [Pixabay asset page](https://pixabay.com/sound-effects/technology-spinning-reel-27903/) |
| Birds | [Pixabay asset page](https://pixabay.com/sound-effects/nature-birds-19624/) |

**UI sound recording note:** `ui1.mp3` and `ui2.mp3` are the developer's own recordings of a physical switch/button being toggled. They were recorded for the project and are not downloaded Pixabay assets.

## 8. Credits & Licences

- **Developer:** Dauren Gabdrakhmanov.
- **Engine:** Unity 6000.6.8f1.
- **Audio source:** [Pixabay](https://pixabay.com/sound-effects/) — free sound-effects library used for the project's downloaded sound effects.
- **Pixabay licence:** [Pixabay Content License](https://pixabay.com/service/license/). Check the current licence terms for the individual assets before redistribution or public release.
- **UI recordings:** `ui1.mp3` and `ui2.mp3` are the developer's own recordings of a physical switch/button toggle. They are original project recordings, separate from the downloaded Pixabay assets.
- Any other third-party models, textures, fonts, packages, or assets used in the final project should be listed with their source and applicable licence.

## 9. Development & Project Information

- **Engine version:** Unity 6000.6.8f1.
- **Repository:** [analit1c/LIGHTKEEPER](https://github.com/analit1c/LIGHTKEEPER).
- **Main Unity project folder:** `Game/`.
- **Main menu scene:** `Assets/Scenes/MainMenu.unity`.
- **Gameplay scene:** `Assets/Scenes/LIGHTKEEPER_Main.unity`.

For the playtest, open the project with the Unity version above and launch the game from the Main Menu scene.
