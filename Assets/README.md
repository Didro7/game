DECISIONS:  Coin Adventure
Assignment 10:  Three Enemy Types
AI tool used: ChatGPT
Project: Unity 6, 2D mobile platformer
AI Log and My Decisions (Week 10)
1. I asked ChatGPT for help with three different enemies: Goblin (Patroller), Ghost (Shooter), and Orc (Charger). I used separate finite state machines (FSMs) and kept the existing scripts instead of adding unnecessary AI scripts.
2. Goblin: It entered the Chase state but did not attack. I used Console messages and found that IsNearPlayer() was false. I tested the attack range in the Inspector and adjusted the enemy setup so it could reach the player.
3. Orc: It fell below the platform, and the attack animation appeared before the dash. I checked its Rigidbody2D and Collider2D setup and changed the sprite order so the warning comes before the dash attack.
4. Sprites and player health: I used AI assistance to prepare enemy sprite images and connect Idle, Walk, Attack, and Hurt sprites. I also connected the existing PlayerHealth script to three hearts and checked damage and Game Over.
5. Facing and level finish: ChatGPT helped me make enemies face their movement or attack direction and set up the end of Level 1 and Level 2. I applied and tested these changes in Unity.
What AI Got Wrong and What I Changed
Some suggestions used different names for similar scripts and confused the project structure. I decided to keep my original script names (GoblinPatrol, GhostEnemy, OrcEnemy, and PlayerHealth) and avoid duplicate scripts. I also tested attack distances and sprite assignments in the Inspector instead of relying only on suggested code.
Phone Playtest and Tuning - Complete After Testing

AI Use Declaration
I used ChatGPT for code suggestions, debugging, sprite preparation, and explanations. I manually made the changes and tested the game in Unity. I did not use an automated coding agent to edit the Unity project.

Assignment 12 - Sound Pass


Adventure Time is a 2D platformer with two playable levels.

The game uses a Unity AudioMixer with Master, Music, SFX, and Tracks groups. It includes sound effects for player actions, collecting coins, enemy attack warnings, UI interactions, winning, and losing.

MusicManager controls two tracks: one for the main menu and one for gameplay.
Settings allows the player to control Music and SFX volume independently. SaveSystem stores these settings in JSON.
The pause system uses a Paused AudioMixer snapshot to make the music quieter and muffled.

Main Scripts

GameSfxManager.cs - gameplay sound effects.
GameSounds.cs - original coin sound handler.
MusicManager.cs - music playback and crossfade.
SceneMusic.cs - chooses music for each scene.
Settings.cs - Music and SFX volume controls.
PauseAudio.cs - mixer snapshots.
SaveSystem.cs - persistent JSON settings.
LevelLoader.cs - loads level data, enemies, and environments.

Assignment 13  Juice Pass

I used ChatGPT to help plan particle effects for coin collection, jumping, damage, death, and winning.
I also added camera shake and a short hit stop to make damage more noticeable and  tested these effects together with the existing pause system.
I compare the game with visual effects enabled and disabled. This allows me to demonstrate the same gameplay event before and after the Juice Pass.
Bloom: threshold 6, intensity 2
Color adjustment: Contrast 20, color white, saturation 10
Vignette: color black, intensity 0.3 smoothness 0.6