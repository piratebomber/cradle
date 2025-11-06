# Cradle iOS

iOS implementation of the Cradle modding framework for Minecraft Bedrock Edition.

## Overview

Cradle iOS provides a Swift-based modding SDK that mirrors the C++ core functionality:

- **Cradle Framework**: Core mod system with EventBus, ModLoader, and CradleMod protocol
- **CradleHost**: Host application that loads and runs mods
- **HelloMod**: Example mod demonstrating the API

## Requirements

- iOS 15.0+ / macOS 12.0+
- Xcode 15.0+
- Swift 5.9+

## Building

### Quick Build (Recommended)

Use the provided build script:

```bash
cd ios
chmod +x build_ios.sh
./build_ios.sh
```

Outputs will be in `build/release/` directory.

### Using Swift Package Manager (Command Line)

```bash
cd ios

# Build all targets
swift build

# Build release version
swift build -c release

# Run the host (macOS only)
swift run CradleHost
```

### Using Xcode

1. Open `ios/Package.swift` in Xcode
2. Select the target you want to build (Cradle, CradleHost, or HelloMod)
3. Build (Cmd+B)

### Building on iOS Device (iSH)

You can build directly on your iOS device using iSH or a-Shell.

See [ISH_SETUP.md](ISH_SETUP.md) for detailed instructions on:
- Installing iSH from App Store
- Setting up Swift compiler
- Running the build script on-device
- Managing files between iSH and iOS

## Project Structure

```
ios/
├── Package.swift                    # Swift Package Manager manifest
├── Cradle/
│   └── Sources/
│       └── Cradle/
│           ├── ModInfo.swift        # Mod metadata structure
│           ├── CradleMod.swift      # Mod protocol
│           ├── EventBus.swift       # Event pub/sub system
│           ├── ModLoader.swift      # Dynamic mod loader
│           └── ModeDetector.swift   # Game mode detection
├── CradleHost/
│   └── main.swift                   # Host application entry point
└── Examples/
    └── HelloMod/
        └── HelloMod.swift           # Example mod
```

## Creating Mods

### 1. Create a new Swift file for your mod

```swift
import Foundation
import Cradle

@objc public class MyMod: NSObject, CradleMod {
    private let modInfo = ModInfo(
        id: "my_mod",
        name: "My Mod",
        version: "1.0.0",
        author: "Your Name"
    )
    
    public var info: ModInfo {
        return modInfo
    }
    
    public required override init() {
        super.init()
    }
    
    public func onLoad(bus: EventBus) {
        bus.subscribe(to: "startup") { event in
            print("[MyMod] Mod started!")
        }
        
        print("[MyMod] Loaded.")
    }
    
    public func onUnload() {
        print("[MyMod] Unloaded.")
    }
}
```

### 2. Build your mod as a framework

Add your mod to `Package.swift`:

```swift
.library(
    name: "MyMod",
    type: .dynamic,
    targets: ["MyMod"]
),
```

### 3. Place the built framework in the mods directory

```bash
swift build
# Framework will be in .build/debug/ or .build/release/
```

## Managing Enabled Mods

Create or edit `~/Library/Application Support/Cradle/enabled_mods.txt`:

```
HelloMod
MyMod
```

One mod name per line. If the file doesn't exist, all mods will be loaded.

## API Reference

### CradleMod Protocol

```swift
public protocol CradleMod: AnyObject {
    func onLoad(bus: EventBus)
    func onUnload()
    var info: ModInfo { get }
}
```

### EventBus

```swift
// Subscribe to events
bus.subscribe(to: "event_name") { event in
    print("Event data: \(event.data)")
}

// Publish events
bus.publish(Event(name: "event_name", data: ["key": "value"]))
```

### Built-in Events

- `startup`: Published when host starts and mods are loaded
- `shutdown`: Published when host is shutting down

## Mode Detection

Cradle automatically detects multiplayer mode and disables mods for online play:

- Checks command line arguments for "server" or "multiplayer"
- Checks `CRADLE_MODE` environment variable
- Defaults to singleplayer

## Notes

- Mods are loaded from the `mods/` directory relative to the host executable
- For iOS apps, mods should be bundled in the app's Resources folder
- Mods must be built as dynamic frameworks (.framework or .dylib)
- The mod class must be named `[ModuleName]Mod` and be `@objc` annotated
- Thread safety: EventBus uses locking for thread-safe pub/sub

## License

Same as parent Cradle project.
