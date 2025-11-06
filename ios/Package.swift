// swift-tools-version: 5.9
import PackageDescription

let package = Package(
    name: "Cradle",
    platforms: [
        .iOS(.v15),
        .macOS(.v12)
    ],
    products: [
        // Cradle framework (core mod system)
        .library(
            name: "Cradle",
            type: .dynamic,
            targets: ["Cradle"]
        ),
        // Host executable
        .executable(
            name: "CradleHost",
            targets: ["CradleHost"]
        ),
        // Example mod
        .library(
            name: "HelloMod",
            type: .dynamic,
            targets: ["HelloMod"]
        )
    ],
    targets: [
        // Core framework
        .target(
            name: "Cradle",
            path: "Cradle/Sources/Cradle"
        ),
        
        // Host app
        .executableTarget(
            name: "CradleHost",
            dependencies: ["Cradle"],
            path: "CradleHost"
        ),
        
        // Example mod
        .target(
            name: "HelloMod",
            dependencies: ["Cradle"],
            path: "Examples/HelloMod"
        )
    ]
)
