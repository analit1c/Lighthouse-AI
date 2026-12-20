# Zombie asset setup

Import the Unity Asset Store package **Stylized Zombie Model + Animations** before opening the test scenes:
[Asset Store package](https://assetstore.unity.com/packages/3d/characters/stylized-zombie-model-animations-314903).

Use the package's URP prefab and materials. Keep the original package files and import settings unmodified. The project expects these paths and files:

- `Assets/Zombie/URP/Prefabs/ZombieMesh.prefab`
- `Assets/Zombie/URP/Materials/ZombieMaterial.mat`
- `Assets/Zombie/Meshes/ZombieMesh.fbx`
- `Assets/Zombie/Animations/ZombieAnimations.fbx`
- `Assets/Zombie/Animations/ZombieAnimController.controller`
- `Assets/Zombie/Textures/ZombieColour.png`
- `Assets/Zombie/Textures/ZombieNormals.png`

If Unity reports missing references, install/import the package from the Asset Store, confirm the files above exist at these exact paths, then allow Unity to finish importing before opening `Assets/_Project/ZombieTests/ZombieGameplayTest.unity`. Do not move or rename the source assets; the prototype references them directly. This repository intentionally does not include the third-party package.