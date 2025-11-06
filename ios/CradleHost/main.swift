import Foundation
import Cradle

/// iOS Cradle Host - loads and runs mods
func main() {
    print("Cradle Host (iOS)")
    
    // Detect game mode
    let args = CommandLine.arguments
    let modeResult = ModeDetector.detect(arguments: args)
    let modeStr: String
    switch modeResult.mode {
    case .multiplayer:
        modeStr = "multiplayer"
    case .singleplayer:
        modeStr = "singleplayer"
    case .unknown:
        modeStr = "unknown"
    }
    
    print("Mode detected: \(modeStr) (\(modeResult.reason))")
    
    // Disable mods for multiplayer
    if modeResult.mode == .multiplayer {
        print("[Cradle] Multiplayer detected. Mods are disabled for online play.")
        return
    }
    
    // Load enabled mods list
    let enabledMods = loadEnabledModsList()
    
    // Initialize mod loader
    let loader = ModLoader()
    
    // Determine mods directory
    let modsPath: String
    if let bundlePath = Bundle.main.resourcePath {
        modsPath = (bundlePath as NSString).appendingPathComponent("mods")
    } else {
        modsPath = FileManager.default.currentDirectoryPath + "/mods"
    }
    
    print("- Loading mods from \(modsPath) (mode: \(modeStr))")
    
    // Load mods
    loader.loadMods(from: modsPath, enabled: enabledMods)
    
    // Publish startup event
    loader.bus().publish(Event(name: "startup", data: ["time": "now"]))
    
    print("Press Ctrl+C to shutdown...")
    
    // Wait for interrupt signal
    let semaphore = DispatchSemaphore(value: 0)
    signal(SIGINT) { _ in
        semaphore.signal()
    }
    semaphore.wait()
    
    // Publish shutdown event
    loader.bus().publish(Event(name: "shutdown", data: [:]))
    
    print("Shutting down...")
}

/// Load the list of enabled mods from application support
func loadEnabledModsList() -> Set<String> {
    var enabled = Set<String>()
    
    // Get application support directory
    if let appSupport = FileManager.default.urls(for: .applicationSupportDirectory, in: .userDomainMask).first {
        let cradleDir = appSupport.appendingPathComponent("Cradle")
        let enabledModsFile = cradleDir.appendingPathComponent("enabled_mods.txt")
        
        if let contents = try? String(contentsOf: enabledModsFile, encoding: .utf8) {
            let lines = contents.components(separatedBy: .newlines)
            for line in lines {
                let trimmed = line.trimmingCharacters(in: .whitespaces)
                if !trimmed.isEmpty {
                    enabled.insert(trimmed)
                }
            }
        }
    }
    
    return enabled
}

// Run the main function
main()
