# Building Cradle iOS with iSH

This guide shows how to build Cradle iOS directly on your iOS device using iSH.

## What is iSH?

iSH is a Linux shell environment for iOS that lets you run command-line tools directly on your iPhone or iPad. It uses Alpine Linux and provides access to package managers and build tools.

## Prerequisites

- iOS 13.0 or later
- At least 2GB of free storage
- iSH app installed from App Store

## Installing iSH

1. Open the **App Store** on your iOS device
2. Search for **"iSH Shell"** (by Theodore Dubois)
3. Install the app (it's free)
4. Open iSH

## Setting Up Build Environment

Once iSH is open, run these commands:

### 1. Update Package Manager

```sh
apk update
apk upgrade
```

### 2. Install Required Tools

```sh
# Install basic build tools
apk add git curl wget

# Install Swift compiler (if available)
# Note: Swift may not be available in Alpine repos
# You may need to use cross-compilation or alternative approaches
apk add clang make cmake

# Install text editor (optional)
apk add nano vim
```

### 3. Install Swift (Alternative Method)

Since Swift is not in Alpine's default repos, you have a few options:

**Option A: Use Termux instead of iSH**
- Termux has better Swift support
- Search for "Termux" in the App Store or F-Droid

**Option B: Cross-compile on macOS**
- Build on a Mac and transfer binaries
- See the main iOS README for macOS build instructions

**Option C: Use pre-built Swift binaries**
```sh
# This is experimental and may not work on all iOS versions
cd ~
wget https://download.swift.org/swift-5.9-release/alpine39/swift-5.9-RELEASE/swift-5.9-RELEASE-alpine.tar.gz
tar xzf swift-5.9-RELEASE-alpine.tar.gz
export PATH="$HOME/swift-5.9-RELEASE-alpine/usr/bin:$PATH"
```

## Cloning the Project

```sh
# Navigate to home directory
cd ~

# Clone the Cradle repository
git clone https://github.com/yourusername/cradle.git

# Or if you have the files locally, use iSH's file import feature:
# 1. Tap the folder icon in iSH
# 2. Select "Import Files"
# 3. Choose your cradle directory
```

## Building Cradle iOS

### Using the Build Script

```sh
# Navigate to iOS directory
cd ~/cradle/ios

# Make build script executable
chmod +x build_ios.sh

# Run the build script
./build_ios.sh
```

The script will:
1. Check for Swift compiler
2. Build the Cradle framework
3. Build the CradleHost app
4. Build the HelloMod example
5. Copy everything to `build/release/`

### Manual Build (if script fails)

```sh
cd ~/cradle/ios

# Build everything
swift build -c release

# Or build individual targets
swift build -c release --product Cradle
swift build -c release --product CradleHost
swift build -c release --product HelloMod
```

## Running Cradle Host

```sh
cd ~/cradle/ios/build/release

# Run the host
./CradleHost
```

## Setting Up Mods

### Enable HelloMod

```sh
# Create Cradle config directory
mkdir -p ~/Library/Application\ Support/Cradle

# Add HelloMod to enabled mods
echo 'HelloMod' > ~/Library/Application\ Support/Cradle/enabled_mods.txt
```

### Verify Mods Directory

```sh
# Mods should be in the mods/ directory
ls -la ~/cradle/ios/build/release/mods/
```

## Troubleshooting

### Swift Not Found

If Swift is not available:
1. Try building on macOS and transferring binaries
2. Use a different iOS terminal app like Termux
3. Wait for Swift Alpine packages to become available

### Permission Denied

```sh
# Make sure scripts are executable
chmod +x build_ios.sh
chmod +x .build/release/CradleHost
```

### Out of Memory

iSH has limited resources. Try:
```sh
# Build in debug mode (faster, less optimization)
swift build
```

### Files Not Found

Make sure you're in the correct directory:
```sh
pwd  # Should show: /root/cradle/ios
ls   # Should show: Package.swift, Cradle/, CradleHost/, etc.
```

## Alternative: Using a-Shell

**a-Shell** is another iOS terminal that has better Swift support:

1. Install **"a-Shell"** from App Store
2. Follow similar steps as above
3. a-Shell includes many build tools pre-installed

## File Management

### Accessing iSH Files from iOS

1. Open the **Files** app on iOS
2. Browse to **"On My iPhone/iPad"** → **"iSH"**
3. Navigate to your build outputs
4. You can copy binaries out of iSH this way

### Importing Files to iSH

1. In iSH, tap the folder icon
2. Select where to import
3. Choose files from iOS Files app

## Performance Notes

- Building on iOS is slower than macOS
- First build takes longest (downloads dependencies)
- Subsequent builds are faster (incremental)
- Consider using release builds only when needed

## See Also

- [Main iOS README](README.md) - Full iOS documentation
- [iSH Documentation](https://ish.app) - Official iSH docs
- [Swift.org](https://swift.org) - Swift compiler downloads
