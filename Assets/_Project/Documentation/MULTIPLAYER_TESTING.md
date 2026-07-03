# 🎮 Local Multiplayer Testing Guide

## Quick Setup (5 minutes)

### Step 1: Create NetworkManager Prefab (2 min)
```
1. Open Unity Editor
2. Tools > Project Setup > Create NetworkManager Prefab
3. Wait for completion
4. Check: Assets/_Project/Prefabs/Managers/NetworkManager.prefab exists
```

### Step 2: Setup in BootScene (1 min)
```
1. Open Assets/_Project/Scenes/BootScene.unity
2. Tools > Project Setup > Setup NetworkManager in Scene
3. In Hierarchy, verify NetworkManager exists
4. Save scene (Cmd+S)
```

### Step 3: Verify Setup (1 min)
```
1. Tools > Project Setup > Verify Network Setup
2. Check Console for checkmarks (✓)
3. All checks should pass
```

### Step 4: Test Local Multiplayer (1 min setup + testing)
Done! Ready to test.

---

## Testing Methods

### Method A: Unity Multiplayer Play Mode (Recommended)

**Best for:** Realistic multiplayer testing

#### Prerequisites
- NetworkManager in BootScene ✓
- Network Prefabs configured ✓
- Package `com.unity.multiplayer.playmode` (automatic in most projects)

#### Setup & Run

```
1. Open BootScene.unity
2. Window > Multiplayer > PlayMode
3. Create Instance button appears
4. Click "Create PlayMode Instance"
5. Launch game (Play button)
6. Two game windows open automatically
```

#### In Game

```
Window 1 (Host):
- Click "Start Host" button

Window 2 (Client - auto-created):
- Wait a few seconds
- Click "Start Client" button
```

#### Verify

```
Console should show:
[NetworkManager] Starting Host session...
[NetworkManager] Host started successfully
[NetworkManager] Client {ID} connected
```

**Advantages:**
- ✓ Real network synchronization
- ✓ Multiple instances
- ✓ Tests actual multiplayer code
- ✓ Best accuracy

---

### Method B: Manual Editor Clone (Fallback)

**Use if:** Multiplayer Play Mode unavailable

#### Setup

```
1. Play game in Editor normally (Cmd+P or Ctrl+P)
2. Don't close it
3. Create second Editor window via Assets menu
4. Or use Edit > Create Standalone Instance
```

#### Run

```
Window 1 (Host):
- In Play Mode
- Click "Start Host"

Window 2 (Client):
- Switch to this window
- Click "Start Client"
```

**Disadvantages:**
- ✗ Same machine (unrealistic latency)
- ✗ Share resources
- Only for debugging

---

### Method C: Build to macOS .app (Required for Acceptance)

**Purpose:** Test actual build, not just Editor

#### Build Steps

```
1. File > Build Settings
2. Platform: macOS
3. Scenes: Only BootScene (and Level scenes if ready)
4. Build Target:
   - Build
   - Select folder: Builds/
   - Wait for completion
5. Output: Builds/WandWarsPotionPanic.app
```

#### Run Host

```bash
# Terminal 1: Start Host from .app
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic

# In game window:
# Click "Start Host"
# See console output
```

#### Run Client

```bash
# Terminal 2: Start Client from .app
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic

# In game window:
# Click "Start Client"
# Should connect to Host
```

#### Verify Connection

```
Look for in Console output:

[NetworkManager] Starting Host session...
[NetworkManager] Host started successfully

[NetworkManager] Starting Client session...
[NetworkManager] Client started successfully
[NetworkManager] Client X connected. Total clients: 2
```

**Why this matters:**
- Tests actual build code
- Finds editor-only bugs
- Ensures multiplayer works in release
- Required for acceptance criteria

---

## Test Scenarios

### Scenario 1: Host + Client (Same Machine)

```
Test: Host and Client on same Mac

Setup:
1. Build macOS .app (Method C)
2. Launch two instances (separate terminals or same terminal with &)

Step by step:
```bash
# Terminal 1: Host
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic &

# Terminal 2: Client (wait 2 seconds)
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic
```

Result:
```
Host window console:
[NetworkManager] Starting Host session...
[NetworkManager] Host started successfully

Client window console:
[NetworkManager] Starting Client session...
[NetworkManager] Client started successfully
[NetworkManager] Client 1 connected. Total clients: 2
```

### Scenario 2: Host in Editor + Client from Build

```
Test: Mixed testing (faster iteration)

Setup:
1. Build macOS .app
2. Play in Editor

Host (Editor):
1. Click Play (Cmd+P)
2. Click "Start Host"
3. See console output

Client (Built .app):
1. Run ./Builds/WandWarsPotionPanic.app/.../MacOS/WandWarsPotionPanic
2. Click "Start Client"
3. Should connect
```

Result:
```
Faster testing without rebuilding for every change
Still tests multiplayer code
Good for development iteration
```

### Scenario 3: Disconnect Test

```
Test: Graceful disconnect

Setup:
1. Host + Client connected (any method above)

Test:
1. Click "Shutdown" in one client
2. Check console for disconnect message
3. Game should not crash
4. Console should show: "[NetworkManager] Client X disconnected"

Result:
✓ No crash
✓ Proper logging
✓ Game remains responsive
```

---

## Console Output Examples

### Successful Host Start
```
[NetworkManager] Starting Host session...
[NetworkManager] Host started successfully
[NetworkManager] Server started successfully
```

### Successful Client Connection
```
[NetworkManager] Starting Client session...
[NetworkManager] Client started successfully
[NetworkManager] Client 1 connected. Total clients: 2
```

### Disconnect
```
[NetworkManager] Client 1 disconnected. Total clients: 1
[NetworkManager] Shutting down network session...
[NetworkManager] Network session shutdown complete
```

### Error: Host Already Running
```
[NetworkManager] Network session already running!
```

---

## Troubleshooting

### Problem: "Start Host/Client" buttons don't appear

**Cause:** NetworkTestUI not in scene

**Fix:**
```
1. Check BootScene hierarchy
2. Verify NetworkManager GameObject exists
3. Verify NetworkTestUI script attached
4. Check script compilation (no errors in Console)
```

### Problem: Client can't connect to Host

**Cause:** Wrong IP/Port or Host not running

**Check:**
```
1. Verify Host started successfully (check Console)
2. Check port not blocked: lsof -i :7777
3. Verify same IP (127.0.0.1 for local)
4. Check firewall: System Settings > Security & Privacy > Firewall
```

**Fix:**
```
1. Tools > Project Setup > Configure Network Transport
2. Verify localhost:7777 is set
3. Add Unity.app to Firewall exceptions (if needed)
```

### Problem: Build crashes on launch

**Cause:** Scripts have compile errors

**Fix:**
```
1. Close .app if running
2. In Editor: Check Console for errors (Ctrl+`)
3. Fix any errors
4. Rebuild: File > Build Settings > Build
```

### Problem: Only one client connects, second hangs

**Cause:** Network config issue

**Fix:**
```
1. Select NetworkManager in scene
2. Check Inspector: NetworkManager component
3. Verify all required components attached
4. Verify Network Config not null
5. Verify Player prefab in Network Prefabs list
```

---

## Checklist: Before Multiplayer Testing

- [ ] NetworkManager prefab created
- [ ] NetworkManager in BootScene
- [ ] NetworkTestUI in scene (or manually call StartHostSession/StartClientSession)
- [ ] Player prefab in Network Prefabs
- [ ] Network transport configured (localhost:7777)
- [ ] No script compilation errors (Console clean)
- [ ] BootScene in Build Settings (first scene)

---

## Next Steps: After Testing

### If tests pass:
```
1. Create Lobby UI (replace NetworkTestUI)
2. Implement player spawn points
3. Add player selection/customization
4. Test with actual gameplay
```

### If tests fail:
```
1. Check Console for detailed error messages
2. Review NETWORKING_SETUP.md troubleshooting section
3. Verify each component exists and is configured
4. Check ProjectSettings > Network Manager settings
```

---

## Performance Notes

For 2-4 local players:

```
Network Sync Rate: 0.1s (10 ticks/sec)
Position Threshold: 0.01 units
Expected latency: <10ms (same machine)
Expected bandwidth: <1KB/s per player
```

If testing on network:
```
Expected latency: 5-50ms (home network)
Adjust sync rate if drops occur: 0.05s = 20 ticks/sec
Monitor Console for frame rate impact
```

---

## Build Size & Performance

After adding network system:

```
Build size increase: ~5-10MB (networking libraries)
Runtime memory: ~50-100MB (typical)
FPS impact: <5% on local testing
Target: 60 FPS on desktop, 30+ on build
```

---

## Files Created

```
Assets/_Project/Scripts/Networking/
├── NetworkManager.cs                    (300 lines)
├── NetworkBootstrap.cs                  (150 lines)
├── NetworkManagerSetupHelper.cs         (250 lines)
├── NetworkPlayerSync.cs                 (100 lines)
└── NetworkTestUI.cs                     (150 lines)

Assets/_Project/Prefabs/Managers/
└── NetworkManager.prefab                (auto-created)

Assets/_Project/Documentation/
└── NETWORKING_SETUP.md                  (full guide)
```

---

## Quick Reference: Menu Items

```
Tools > Project Setup > Create NetworkManager Prefab
Tools > Project Setup > Setup NetworkManager in Scene
Tools > Project Setup > Configure Network Transport
Tools > Project Setup > Verify Network Setup
```

---

**Ready to test!** 🎮

Start with **Method A (Multiplayer Play Mode)** for best results.
Then test with **Method C (Build)** to verify actual release.

---

**Last Updated:** 2026-07-01
**Testing Version:** 1.0.0
