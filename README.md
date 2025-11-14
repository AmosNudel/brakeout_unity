# Breakout Game

A classic Breakout-style game built with Unity, featuring retro-style graphics, power-ups, combo scoring, and smooth gameplay mechanics.

## 🎮 Features

- **Classic Breakout Gameplay**: Control the paddle to bounce the ball and destroy all bricks
- **Power-ups**:
  - Multi-ball bricks that spawn additional balls
  - Grow paddle power-up for easier ball catching
- **Combo System**: Chain brick destructions for bonus points
- **Lives System**: 3 lives to clear the level
- **Retro Aesthetic**: 80s-inspired graphics and fonts
- **Background Music**: Dynamic music system with multiple tracks
- **Sound Effects**: Retro-style SFX for paddle hits, brick destruction, and more
- **UI System**: Complete UI with score, lives display, and settings

## 🛠️ Requirements

- **Unity Version**: Unity 2022.3 LTS or later
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Input System**: Unity Input System package

## 📦 Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/yourusername/Breakout.git
   ```

2. Open the project in Unity Hub

3. Unity will automatically import all required packages and assets

4. Open the scene: `Assets/Scenes/SampleScene.unity`

5. Press Play to start the game!

## 🎯 How to Play

- **Space**: Launch the ball (when ball is attached to paddle)
- **Arrow Keys / A/D**: Move the paddle left and right
- **Goal**: Destroy all bricks to complete the level
- **Lives**: You have 3 lives. Lose a life if the ball falls below the screen
- **Combo**: Destroy bricks quickly in succession for combo multipliers

## 📁 Project Structure

```
Assets/
├── Animation/          # Animation controllers
├── Audio/              # Music and sound effects
│   ├── Music/         # Background music tracks
│   └── SFX/           # Sound effects
├── Fonts/              # Custom fonts
├── Input/              # Input system actions
├── Materials/          # Physics materials
│   └── Physics/       # Bouncy material for ball
├── Prefabs/            # Game object prefabs
├── Scenes/             # Unity scenes
├── Scripts/            # C# scripts
│   ├── BallController.cs
│   ├── Brick.cs
│   ├── BrickBall.cs
│   ├── BrickGrow.cs
│   ├── GameManager.cs
│   ├── LevelBuilder.cs
│   ├── PaddleController.cs
│   ├── PaddleGrow.cs
│   ├── UIManager.cs
│   ├── BackgroundMusicPlayer.cs
│   └── ScreenBoundsSetup.cs
├── Settings/           # Unity settings and profiles
└── Sprites/            # Game sprites
    ├── Game/          # Game sprites (ball, paddle, bricks)
    └── UI/             # UI sprites
```

## 🎨 Scripts Overview

- **GameManager**: Manages game state, scoring, lives, and combo system
- **BallController**: Handles ball physics, launching, and collision detection
- **PaddleController**: Controls paddle movement and input
- **Brick**: Base brick class with destruction logic
- **BrickBall**: Special brick that spawns additional balls
- **BrickGrow**: Special brick that grows the paddle
- **LevelBuilder**: Procedurally generates brick layouts
- **UIManager**: Manages UI updates and display
- **BackgroundMusicPlayer**: Handles background music playback
- **ScreenBoundsSetup**: Sets up screen boundaries for gameplay

## 🎵 Audio

The game includes:

- Multiple background music tracks (Troubadeck series)
- Retro-style sound effects for:
  - Paddle hits
  - Brick destruction
  - Power-up collection
  - Ball fall

## 🚀 Building

### WebGL Build

1. File → Build Settings
2. Select WebGL platform
3. Click Build
4. Output will be in the `build/` folder

### Other Platforms

The project can be built for Windows, Mac, Linux, Android, iOS, and more through Unity's Build Settings.

## 📝 License

[Add your license here]

## 👤 Author

[Your name/username]

## 🙏 Acknowledgments

- Retro sound effects and music from Troubadeck
- Unity Technologies for the Unity Engine
