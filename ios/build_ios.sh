#!/bin/sh
# Cradle iOS Build Script
# This script builds the Cradle iOS framework and host app
# Can be run on macOS or in iSH on iOS

set -e

echo "==================================="
echo "Cradle iOS Build Script"
echo "==================================="

# Detect environment
if [ -f /etc/ish-version ]; then
    echo "Running in iSH environment"
    IN_ISH=1
else
    echo "Running in native environment"
    IN_ISH=0
fi

# Check for Swift
if ! command -v swift >/dev/null 2>&1; then
    echo "Error: Swift is not installed"
    if [ $IN_ISH -eq 1 ]; then
        echo "Please install Swift in iSH:"
        echo "  apk add swift"
    else
        echo "Please install Xcode or Swift toolchain"
    fi
    exit 1
fi

# Get script directory
SCRIPT_DIR=$(dirname "$0")
cd "$SCRIPT_DIR"

echo ""
echo "Step 1: Cleaning previous build..."
rm -rf .build
rm -rf build

echo ""
echo "Step 2: Building Cradle framework..."
swift build -c release --product Cradle

echo ""
echo "Step 3: Building CradleHost executable..."
swift build -c release --product CradleHost

echo ""
echo "Step 4: Building HelloMod example..."
swift build -c release --product HelloMod

echo ""
echo "Step 5: Creating output directory..."
mkdir -p build/release

echo ""
echo "Step 6: Copying binaries..."
cp -r .build/release/Cradle.framework build/release/ 2>/dev/null || \
cp .build/release/libCradle.dylib build/release/ 2>/dev/null || \
echo "Warning: Cradle library not found in expected location"

cp .build/release/CradleHost build/release/ 2>/dev/null || \
echo "Warning: CradleHost not found"

cp -r .build/release/HelloMod.framework build/release/ 2>/dev/null || \
cp .build/release/libHelloMod.dylib build/release/ 2>/dev/null || \
echo "Warning: HelloMod not found"

echo ""
echo "Step 7: Creating mods directory..."
mkdir -p build/release/mods

# Copy HelloMod to mods directory
if [ -d build/release/HelloMod.framework ]; then
    cp -r build/release/HelloMod.framework build/release/mods/
elif [ -f build/release/libHelloMod.dylib ]; then
    cp build/release/libHelloMod.dylib build/release/mods/HelloMod.dylib
fi

echo ""
echo "==================================="
echo "Build completed successfully!"
echo "==================================="
echo ""
echo "Output location: build/release/"
echo ""
echo "To run the host:"
echo "  cd build/release"
echo "  ./CradleHost"
echo ""
echo "To create enabled_mods.txt:"
echo "  mkdir -p ~/Library/Application\ Support/Cradle"
echo "  echo 'HelloMod' > ~/Library/Application\ Support/Cradle/enabled_mods.txt"
echo ""
