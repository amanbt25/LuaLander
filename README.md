🚀 Lunar Lander 2D:-


A polished 2D physics-based arcade game built in Unity (C#) inspired by the classic Lunar Lander.
Players must navigate a lander through various terrain, manage limited fuel, avoid hazards, pick up coins, and touch down safely on landing pads.


📸 Overview & Gameplay:-

1.) Physics-Driven Controls: Precise thrust and rotation controls built on Unity's 2D physics system.
2.) Fuel & Flight Dynamics: Players must balance gravity, velocity, and dynamic fuel usage to reach the pad safely.
3.) Adaptive Camera System: Powered by Unity Cinemachine, smoothly transitioning targets and auto-zooming between wide level overviews and close-up flight tracking.
4.) Level Progression: Dynamic level loading system supporting multi-level setups, customized starting positions, and varying camera zoom settings.
5.) Comprehensive Stats HUD: Displays live velocity ($X$ & $Y$), altitude, remaining fuel, active timer, and total score.
6.) Audio & Settings System: Dedicated Sound and Music managers featuring volume cycling, persistence across scene reloads, and menu controls.


🎮 How to Play:-

Action               Keyboard Input
Main Thruster        Space / W / Up Arrow
Rotate Left          A / Left Arrow
Rotate Right         D / Right Arrow
Pause Game           Escape / P


Gameplay Rules:-

1.) Landing: Touch down gently on the designated landing pad at low speed. Fast landings or landing at steep angles will result in a crash!
2.) Fuel: Every second of thrust consumes fuel. If fuel runs out, maneuverability is lost!
3.) Coins & Score: Pick up floating coins for bonus points (+500 pts) before landing to maximize your score.


🛠️ Tech Stack & Architecture:-

1.) Engine: Unity (2022 LTS or newer)
2.) Language: C#
3.)Package Dependencies:
    -> Unity Cinemachine (Camera Management)
    -> TextMeshPro (UI Systems)
    -> InputSystem / Native Input


Assets/Scripts/


 ├── GameManager.cs              # Game state, level loading, score & timer logic
 ├── GameLevel.cs                # Level parameters (start positions, zoom sizes, level IDs)
 ├── Lander.cs                   # Player physics, thrust, fuel tracking, & landing events
 ├── CinemachineCameraZoom2D.cs  # Smooth camera orthographic zoom interpolation
 ├── MusicManager.cs             # Persistent music playback & volume cycling
 ├── SoundManager.cs             # Audio source handling & sound effects
 ├── SceneLoader.cs              # Global scene loading manager
 ├── StatsUI.cs                  # Real-time player HUD interface
 ├── PausedUI.cs                 # In-game pause menu & sound options
 └── MainMenuUI.cs               # Main menu UI handler
    
