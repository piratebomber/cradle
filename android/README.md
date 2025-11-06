# Cradle Android

Android implementation of the Cradle modding framework for Minecraft Bedrock Edition.

## Overview

Cradle Android provides a Kotlin-based modding SDK that mirrors the C++ core functionality:

- **Cradle Library**: Core mod system with EventBus, ModLoader, and CradleMod interface
- **Cradle Host App**: Host application that loads and runs mods
- **HelloMod**: Example mod demonstrating the API

## Requirements

- Android Studio Arctic Fox or newer
- Android SDK 24+ (Android 7.0 Nougat)
- Kotlin 1.9.20+
- Gradle 8.2+

## Building

### Quick Build (Recommended)

Use the provided build script:

```bash
cd android
chmod +x build_android.sh
./build_android.sh
```

Outputs will be in `build/outputs/` directory:
- `CradleHost.apk` - Main application
- `cradle-release.aar` - Core library
- `hellomod-release.aar` - Example mod

### Using Android Studio

1. Open `android/` directory in Android Studio
2. Sync Gradle files
3. Select build variant (debug/release)
4. Build → Make Project (Ctrl+F9)
5. Run the app on device/emulator

### Using Gradle Command Line

```bash
cd android

# Build all modules
./gradlew build

# Build and install app on connected device
./gradlew installDebug

# Build release APK
./gradlew assembleRelease
```

## Project Structure

```
android/
├── settings.gradle.kts              # Gradle settings
├── build.gradle.kts                 # Root build configuration
├── cradle/                          # Core library module
│   ├── build.gradle.kts
│   └── src/main/java/com/cradle/
│       ├── ModInfo.kt               # Mod metadata
│       ├── CradleMod.kt             # Mod interface
│       ├── EventBus.kt              # Event pub/sub system
│       ├── ModLoader.kt             # Dynamic mod loader
│       └── ModeDetector.kt          # Game mode detection
├── app/                             # Host application module
│   ├── build.gradle.kts
│   └── src/main/
│       ├── AndroidManifest.xml
│       └── java/com/cradle/host/
│           └── MainActivity.kt      # Host activity
└── examples/
    └── hellomod/                    # Example mod module
        ├── build.gradle.kts
        └── src/main/java/com/mods/hellomod/
            └── HelloMod.kt
```

## Creating Mods

### 1. Create a new library module

In Android Studio:
- File → New → New Module → Android Library
- Module name: `yourmod`
- Package name: `com.mods.yourmod`

### 2. Add Cradle dependency

In your mod's `build.gradle.kts`:

```kotlin
dependencies {
    implementation(project(":cradle"))
}
```

### 3. Implement CradleMod interface

```kotlin
package com.mods.yourmod

import com.cradle.*

class YourMod : CradleMod {
    override val info = ModInfo(
        id = "your_mod",
        name = "Your Mod",
        version = "1.0.0",
        author = "Your Name"
    )
    
    override fun onLoad(bus: EventBus) {
        bus.subscribe("startup") { event ->
            println("[YourMod] Mod started!")
        }
        
        println("[YourMod] Loaded.")
    }
    
    override fun onUnload() {
        println("[YourMod] Unloaded.")
    }
}
```

### 4. Build your mod

```bash
./gradlew :yourmod:assembleRelease
```

The output will be in `yourmod/build/outputs/aar/yourmod-release.aar`

### 5. Deploy mod to device

Convert AAR to DEX or package as APK, then place in the mods directory:

```bash
# On device: /data/data/com.cradle.host/files/mods/
adb push yourmod.jar /data/data/com.cradle.host/files/mods/
```

## Managing Enabled Mods

Create or edit `/data/data/com.cradle.host/files/enabled_mods.txt`:

```
hellomod
yourmod
```

One mod name per line. If the file doesn't exist, all mods will be loaded.

## API Reference

### CradleMod Interface

```kotlin
interface CradleMod {
    fun onLoad(bus: EventBus)
    fun onUnload()
    val info: ModInfo
}
```

### EventBus

```kotlin
// Subscribe to events
bus.subscribe("event_name") { event ->
    println("Event data: ${event.data}")
}

// Publish events
bus.publish(Event(name = "event_name", data = mapOf("key" to "value")))
```

### Built-in Events

- `startup`: Published when host starts and mods are loaded
- `shutdown`: Published when host is shutting down

## Mode Detection

Cradle automatically detects multiplayer mode and disables mods for online play:

- Checks command line arguments for "server" or "multiplayer"
- Checks `cradle.mode` system property
- Defaults to singleplayer

## Dynamic Class Loading

Cradle Android uses `DexClassLoader` to load mods at runtime:

- Supports `.jar`, `.apk`, and `.dex` files
- Mods must follow naming convention: `com.mods.<modname>.<ModName>Mod`
- Example: `hellomod.jar` → `com.mods.hellomod.HelloMod`

## Notes

- Mods are loaded from the app's private files directory: `/data/data/com.cradle.host/files/mods/`
- Thread safety: EventBus uses thread-safe collections (ConcurrentHashMap, CopyOnWriteArrayList)
- Minimum Android version: API 24 (Android 7.0)
- All mods must implement the `CradleMod` interface
- Mods are isolated - they cannot directly interact with each other, only through events

## Testing Mods

Use Android Logcat to see mod output:

```bash
adb logcat | grep -E "Cradle|HelloMod"
```

## License

Same as parent Cradle project.
