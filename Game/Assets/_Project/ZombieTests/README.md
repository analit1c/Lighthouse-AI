# Isolated Zombie Enemy System

This folder contains the prototype gameplay Prefab, AI/health/death and target scripts, animation test assets, a standalone gameplay test scene, and its NavMesh. It is not integrated into the main game.

## Run the test

1. Import the package described in [ZOMBIE_ASSET_SETUP.md](ZOMBIE_ASSET_SETUP.md).
2. Open `Assets/_Project/ZombieTests/ZombieGameplayTest.unity` and enter Play Mode.
3. Move the test player with WASD. Observe the zombie idle while stationary, then pursue and attack. Move close to trigger attacks; use Left Mouse Button to hit the zombie. Three valid hits kill it. Watch the forward fall and wait for the spawner to replace it.

Production defaults: 30 zombie HP, 10 damage per player hit, 5 damage per zombie hit, at most two living zombies, and a 60-second spawn cooldown. The scene's short cooldown override is disabled by default.