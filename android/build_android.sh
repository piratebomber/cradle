#!/bin/bash
# Cradle Android Build Script
# This script builds the Cradle Android app and libraries

set -e

echo "==================================="
echo "Cradle Android Build Script"
echo "==================================="

# Get script directory
SCRIPT_DIR=$(dirname "$0")
cd "$SCRIPT_DIR"

# Check for Gradle wrapper
if [ ! -f ./gradlew ]; then
    echo "Error: Gradle wrapper not found"
    echo "Generating Gradle wrapper..."
    
    # Check for gradle
    if ! command -v gradle >/dev/null 2>&1; then
        echo "Error: Gradle is not installed"
        echo "Please install Gradle or Android Studio"
        exit 1
    fi
    
    gradle wrapper
fi

# Make gradlew executable
chmod +x ./gradlew

echo ""
echo "Step 1: Cleaning previous build..."
./gradlew clean

echo ""
echo "Step 2: Building Cradle library..."
./gradlew :cradle:assembleRelease

echo ""
echo "Step 3: Building HelloMod example..."
./gradlew :examples:hellomod:assembleRelease

echo ""
echo "Step 4: Building Cradle Host app..."
./gradlew :app:assembleRelease

echo ""
echo "Step 5: Creating output directory..."
mkdir -p build/outputs

echo ""
echo "Step 6: Copying build artifacts..."

# Copy APK
if [ -f app/build/outputs/apk/release/app-release-unsigned.apk ]; then
    cp app/build/outputs/apk/release/app-release-unsigned.apk build/outputs/CradleHost.apk
    echo "✓ CradleHost APK copied"
elif [ -f app/build/outputs/apk/release/app-release.apk ]; then
    cp app/build/outputs/apk/release/app-release.apk build/outputs/CradleHost.apk
    echo "✓ CradleHost APK copied"
else
    echo "⚠ Warning: CradleHost APK not found"
fi

# Copy AAR files
if [ -f cradle/build/outputs/aar/cradle-release.aar ]; then
    cp cradle/build/outputs/aar/cradle-release.aar build/outputs/
    echo "✓ Cradle library AAR copied"
else
    echo "⚠ Warning: Cradle AAR not found"
fi

if [ -f examples/hellomod/build/outputs/aar/hellomod-release.aar ]; then
    cp examples/hellomod/build/outputs/aar/hellomod-release.aar build/outputs/
    echo "✓ HelloMod AAR copied"
else
    echo "⚠ Warning: HelloMod AAR not found"
fi

echo ""
echo "==================================="
echo "Build completed successfully!"
echo "==================================="
echo ""
echo "Output location: build/outputs/"
echo ""
echo "Build artifacts:"
echo "  - CradleHost.apk     : Main application"
echo "  - cradle-release.aar : Core library"
echo "  - hellomod-release.aar : Example mod"
echo ""
echo "To install on connected device:"
echo "  adb install build/outputs/CradleHost.apk"
echo ""
echo "To sign the APK (required for installation):"
echo "  See android/README.md for signing instructions"
echo ""
