# Multiplayer Networking Setup

## Overview

This document describes the multiplayer networking system for Wand Wars: Potion Panic.

**Networking Stack:**
- **Netcode for GameObjects** 1.10.0 (main multiplayer framework)
- **Unity Transport** 1.4.1 (network transport layer)
- **Relay Service** 1.0.5 (cloud P2P relay)
- **Lobby Service** 1.1.2 (player discovery)

## Architecture

### Network Layers

```
Application Layer (Game Logic)
├── PlayerController (Local Input)
├── SpellCaster (Local Effects)
└── GameManager (Game State)
         ↓
Synchronization Layer
├── NetworkManager (Session Control)
├── NetworkPlayerSync (Position/Actions)
└── Network Events (RPCs)
         ↓
Transport Layer
├── UnityTransport (UDP/TCP)
└── NetworkConfig (Prefab Registry)
         ↓
Cloud Services (Optional)
├── Relay Service (P2P Connection)
├── Lobby Service (Player Discovery)
└── Authentication (Login)
```

### Key Components

#### NetworkManager
**Location:** `Assets/_Project/Scripts/Networking/NetworkManager.cs`

Singleton managing:
- Host/Client/Server initialization
- Session lifecycle
- Event callbacks for connections
- Network state (connected clients, local ID)

```csharp
// Start Host
NetworkManager.Instance.StartHostSession();

// Start Client
NetworkManager.Instance.StartClientSession();

// Subscribe to events
NetworkManager.OnClientConnected += MyCallback;
NetworkManager.OnClientDisconnected += MyCallback;
```

#### NetworkBootstrap
**Location:** `Assets/_Project/Scripts/Networking/NetworkBootstrap.cs`

Helper script for:
- Loading NetworkManager prefab
- Session initialization
- Scene loading after network ready
- Shutdown management

#### NetworkPlayerSync
**Location:** `Assets/_Project/Scripts/Networking/NetworkPlayerSync.cs`

Per-player synchronization:
- Position/rotation updates
- Action synchronization (spells, interactions)
- RPC calls for networked events

## Setup Instructions

### Step 1: Create NetworkManager Prefab

1. **Open Editor**
2. **Tools > Project Setup > Create NetworkManager Prefab**
3. Prefab saved to: `Assets/_Project/Prefabs/Managers/NetworkManager.prefab`

**What it does:**
- Creates GameObject with NetworkManager components
- Adds Netcode NetworkManager
- Adds UnityTransport
- Configures Network Config
- Registers Player prefab in Network Prefabs

### Step 2: Setup in Boot Scene

1. **Open BootScene**
2. **Tools > Project Setup > Setup NetworkManager in Scene**
3. This instantiates NetworkManager in BootScene
4. Mark as "Don't Destroy on Load" (automatic)

### Step 3: Configure Transport (Optional)

Default settings work for local testing:
```
Host: 127.0.0.1
Port: 7777
```

To change:
1. **Tools > Project Setup > Configure Network Transport**
2. Or manually edit UnityTransport component in Inspector

### Step 4: Verify Setup

1. **Tools > Project Setup > Verify Network Setup**
2. Check Console for status
3. Should see:
   - ✓ NetworkManager component found
   - ✓ Netcode NetworkManager found
   - ✓ UnityTransport found
   - ✓ Network Prefabs configured

## Testing Multiplayer

### Local Testing (Editor + Editor Clone)

#### Prerequisites
- NetworkManager in BootScene
- Player prefab registered in Network Prefabs

#### Method 1: Unity Multiplayer Play Mode (Recommended)

**Requires:** Package `com.unity.multiplayer.playmode` (install if missing)

```
Window > Multiplayer > PlayMode

1. Enable "Multiplayer Window"
2. Click "Create PlayMode Instance"
3. Launch 2+ instances
4. One starts as Host, others as Client
```

**Advantages:**
- ✓ Tests real network code
- ✓ Simulates real latency
- ✓ Better accuracy than Editor clone

#### Method 2: Editor Clone (Fallback)

If Multiplayer Play Mode unavailable:

```
1. Play game in Editor (Host window)
2. Create Editor clone: Assets > Tools > Create Standalone Instance
3. In clone, connect as Client
```

**Disadvantages:**
- ✗ Same machine (no latency)
- ✗ Not true multiplayer test
- Use only for quick debugging

### Testing from Built .app (Recommended)

**This is required for acceptance criteria!**

#### Build Settings

1. **File > Build Settings**
2. **Scenes:** Ensure BootScene is first
3. **Target Platform:** macOS
4. **Architecture:** Apple Silicon or Intel (match your Mac)
5. **Build**

#### Run Test

```bash
# In one terminal: Run Host from .app
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic

# In another terminal: Run Client from .app (different instance)
./Builds/WandWarsPotionPanic.app/Contents/MacOS/WandWarsPotionPanic
```

**In game:**
- First .app click "Start Host"
- Second .app click "Start Client"
- Should connect and sync

### Testing: Host in Editor + Client from Build

**Recommended for development:**

```
1. Play in Editor (Host) - easier debugging
2. Run built .app as Client - tests build
3. Verify connection in Console
```

## Usage Examples

### Start Host Session

```csharp
// Method 1: Using NetworkBootstrap
var bootstrap = GetComponent<NetworkBootstrap>();
bootstrap.StartHostSession();

// Method 2: Direct
NetworkManager.Instance.StartHostSession();
```

### Start Client Session

```csharp
// Method 1: Using NetworkBootstrap
var bootstrap = GetComponent<NetworkBootstrap>();
bootstrap.StartClientSession();

// Method 2: Direct
NetworkManager.Instance.StartClientSession();
```

### Handle Connection Events

```csharp
private void OnEnable()
{
    NetworkManager.OnClientConnected += OnClientConnected;
    NetworkManager.OnClientDisconnected += OnClientDisconnected;
    NetworkManager.OnHostStarted += OnHostStarted;
}

private void OnDisable()
{
    NetworkManager.OnClientConnected -= OnClientConnected;
    NetworkManager.OnClientDisconnected -= OnClientDisconnected;
    NetworkManager.OnHostStarted -= OnHostStarted;
}

private void OnClientConnected()
{
    Debug.Log("Client connected!");
}

private void OnClientDisconnected()
{
    Debug.Log("Client disconnected!");
}

private void OnHostStarted()
{
    Debug.Log("Host started!");
    // Load gameplay scene
}
```

### Synchronize Network Action

```csharp
public class PlayerController : MonoBehaviour
{
    private NetworkPlayerSync _networkSync;
    
    public void CastSpell(int spellId)
    {
        // Local effect
        PlaySpellEffect(spellId);
        
        // Sync to other players
        _networkSync.SyncAction("CastSpell", new object[] { spellId });
    }
    
    public void PerformNetworkAction(string actionName, object[] parameters)
    {
        switch (actionName)
        {
            case "CastSpell":
                int spellId = (int)parameters[0];
                PlaySpellEffect(spellId);
                break;
        }
    }
}
```

## Network Prefabs Configuration

### Automatic (via Helper)

```
Tools > Project Setup > Create NetworkManager Prefab
```

Auto-adds Player prefab.

### Manual

1. **Select NetworkManager in scene**
2. **Inspector > NetworkManager > Network Config**
3. **Network Prefabs > Add Element**
4. **Drag Player prefab into Prefab field**
5. **Save scene**

## Troubleshooting

### "NetworkManager already exists"

**Cause:** Multiple NetworkManager instances

**Fix:** Check BootScene hierarchy, delete duplicate

```csharp
// In code: Automatic singleton pattern prevents this
// In Editor: Manually delete duplicate GameObjects
```

### Connection fails (Client can't connect to Host)

**Check:**
1. Both on same IP/Port
2. Host started successfully (check Console)
3. Firewall not blocking port 7777

**Test:**
```bash
# Ping host from client machine
ping 127.0.0.1

# Check port listening (macOS)
lsof -i :7777
```

### Players not syncing position

**Check:**
1. NetworkPlayerSync component on Player prefab
2. Player prefab in Network Prefabs list
3. Update rate (_syncRate) not too slow
4. No exceptions in Console

**Debug:**
```csharp
private void Update()
{
    Debug.Log($"Position: {transform.position}, Owner: {IsOwner}");
}
```

### Disconnect doesn't log

**Check:**
1. Subscription to OnClientDisconnected
2. Not catching exceptions silently
3. Check Console for errors

**Verify:**
```csharp
private void Start()
{
    NetworkManager.OnClientDisconnected += () =>
    {
        Debug.Log("Disconnect event fired!");
    };
}
```

## Performance Considerations

### Network Tickrate
```csharp
// In NetworkManager
_syncRate = 0.1f;  // Sync every 100ms (10 ticks/sec)
// Adjust based on game needs
```

### Bandwidth Optimization
```csharp
// Only sync if position changed significantly
if (Vector3.Distance(newPos, lastPos) > _positionSyncThreshold)
{
    SendPositionSync();
}
```

### Large Player Counts

For 4 players:
```csharp
_syncRate = 0.05f;  // 20 ticks/sec
_positionSyncThreshold = 0.05f;  // Higher threshold to reduce messages
```

## Acceptance Criteria Validation

### Requirement 1: Single Instance
✓ Singleton pattern in NetworkManager
✓ Checks for duplicate on Awake
✓ Automatic cleanup on duplicate

### Requirement 2: Host in Play Mode
✓ StartHostSession() method
✓ NetworkBootstrap.StartHostSession()
✓ Test UI with "Start Host" button

### Requirement 3: Client via Editor Clone
✓ StartClientSession() method
✓ Multiplayer Play Mode support
✓ Manual Editor clone fallback

### Requirement 4: Disconnect Logging
✓ OnClientDisconnected event
✓ Console logging in callbacks
✓ No crash on disconnect

### Requirement 5: Build Testing
✓ Build to .app supported
✓ Network code works in build
✓ Can run Host + Client from separate .apps

## Future Improvements

- [ ] Implement Relay Service for P2P (NAT traversal)
- [ ] Add Lobby service for matchmaking
- [ ] Implement smooth position interpolation
- [ ] Add lag compensation for input
- [ ] Network debug visualization
- [ ] Connection quality monitoring
- [ ] Bandwidth usage tracking
- [ ] Graceful reconnection handling

## File Structure

```
Assets/_Project/Scripts/Networking/
├── NetworkManager.cs           - Singleton session manager
├── NetworkBootstrap.cs         - Bootstrap helper
├── NetworkManagerSetupHelper.cs - Editor tools
├── NetworkPlayerSync.cs        - Per-player sync
└── NetworkTestUI.cs            - Temporary test UI

Assets/_Project/Prefabs/Managers/
└── NetworkManager.prefab       - Main prefab (created by helper)
```

## Related Documentation

- **ARCHITECTURE.md** - Networking architecture section
- **TECH_STACK.md** - Networking packages
- **PROJECT_STRUCTURE.md** - Networking folder structure
- **Assets/_Project/Documentation/INPUT_SYSTEM_SETUP.md** - Input sync

---

**Last Updated:** 2026-07-01
**Network System Version:** 1.0.0
**Tested with:** Netcode 1.10.0, Transport 1.4.1
