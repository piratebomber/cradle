import Foundation

/// Game mode types
public enum GameMode {
    case singleplayer
    case multiplayer
    case unknown
}

/// Result of mode detection
public struct ModeDetectionResult {
    public let mode: GameMode
    public let reason: String
    
    public init(mode: GameMode, reason: String) {
        self.mode = mode
        self.reason = reason
    }
}

/// Detects game mode to disable mods for multiplayer
public class ModeDetector {
    
    /// Detect game mode from launch arguments
    /// - Parameter arguments: Command line arguments
    /// - Returns: Detection result
    public static func detect(arguments: [String]) -> ModeDetectionResult {
        // Check for multiplayer indicators in arguments
        for arg in arguments {
            let lowercased = arg.lowercased()
            if lowercased.contains("server") || lowercased.contains("multiplayer") {
                return ModeDetectionResult(mode: .multiplayer, reason: "Detected multiplayer argument: \(arg)")
            }
        }
        
        // Check environment or user defaults for mode hints
        if let modeEnv = ProcessInfo.processInfo.environment["CRADLE_MODE"] {
            if modeEnv.lowercased() == "multiplayer" {
                return ModeDetectionResult(mode: .multiplayer, reason: "CRADLE_MODE=multiplayer")
            }
        }
        
        // Default to singleplayer for safety
        return ModeDetectionResult(mode: .singleplayer, reason: "No multiplayer indicators found")
    }
}
