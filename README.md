# Wand Wars: Potion Panic

A fast-paced multiplayer potion-mixing game built with Unity 6.

## 📋 Project Information

- **Engine**: Unity 6000.5.1f1
- **Platforms**: Windows, macOS, Linux, WebGL
- **Project Type**: Multiplayer Game
- **Environment**: macOS (Apple Silicon or Intel), Unity Hub
- **Project Path**: ~/Projects/WandWarsPotionPanic

## 🎯 MVP Scope

The Minimum Viable Product includes:

- Basic potion crafting mechanics
- Local and network multiplayer support
- Simple UI for game menu and HUD
- Basic audio and visual effects
- Essential networking infrastructure for player synchronization

## 🚀 Getting Started

### Prerequisites

- **Unity 6000.5.1f1** or later
- Git (for version control)
- macOS, Windows, or Linux

### Installation

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd WandWarsPotionPanic
   ```

2. Open the project in Unity:
   - Launch Unity Hub
   - Click "Open Project"
   - Select the `WandWarsPotionPanic` directory
   - Wait for the project to load and compile

3. Load the main scene:
   - In the Project panel, navigate to `Assets/_Project/Scenes/`
   - Double-click the main scene to open it

### Running the Project

- **Play in Editor**: Click the Play button in the top center of the Unity Editor
- **Build for Platform**: 
  - Go to `File` > `Build Settings`
  - Select your target platform
  - Click `Build and Run`

## 📁 Project Structure

```
Assets/
├── _Project/
│   ├── Art/              # 3D models, sprites, particle effects
│   ├── Audio/            # Music and sound effects
│   ├── Networking/       # Network synchronization scripts
│   ├── Prefabs/          # Reusable game object templates
│   ├── Scenes/           # Game scenes
│   ├── ScriptableObjects/# Data assets
│   ├── Scripts/          # C# game logic
│   ├── Tests/            # Unit and integration tests
│   └── UI/               # UI prefabs and scripts
```

## 🌿 Git Workflow

### Branch Strategy

We follow a Git Flow branching model:

- **main**: Production-ready code. Always stable.
  - Tag each release with version numbers
  - Protected branch - requires pull requests and reviews

- **develop**: Development branch integrating features
  - Base branch for feature development
  - Should be stable and ready for release preparation

- **feature/\***: Feature branches from `develop`
  - Name format: `feature/feature-name`
  - Example: `feature/potion-crafting-ui`

- **bugfix/\***: Bug fix branches from `develop`
  - Name format: `bugfix/bug-name`
  - Example: `bugfix/network-sync-issue`

- **release/\***: Release preparation branches from `develop`
  - Name format: `release/v1.0.0`
  - Only bug fixes and release preparation

### Commit Guidelines

- Write clear, descriptive commit messages
- Use imperative mood: "Add feature" not "Added feature"
- Keep commits atomic - one logical change per commit
- Example: `git commit -m "Add potion mixing mechanic"`

### Pull Request Process

1. Create a feature branch: `git checkout -b feature/your-feature develop`
2. Make your changes and commit
3. Push to remote: `git push origin feature/your-feature`
4. Create a Pull Request to `develop`
5. Wait for code review and CI checks
6. Merge when approved

## 🔒 .gitignore Configuration

The repository is configured to ignore:

- **Unity Build Artifacts**: Library/, Temp/, Obj/, Build/
- **IDE Settings**: .vs/, .idea/, .vscode/
- **macOS Files**: .DS_Store, .AppleDouble, .Spotlight-V100, .Trashes, .fseventsd, *.xcuserstate
- **Generated Files**: User preferences, temporary editor files

## 📝 Notes for Developers

- **Case Sensitivity**: File names are case-sensitive on macOS and Linux but not on Windows. Avoid creating files that differ only in case (e.g., `Player.cs` and `player.cs`).
- **Large Files**: Use Git LFS for large binary assets (audio files, textures > 5MB)
- **Project Settings**: Keep `ProjectSettings/` committed - it contains essential project configuration

## 📄 License

[Add your license here]

## 👥 Contributing

See CONTRIBUTING.md for detailed guidelines (if available).
