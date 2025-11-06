package com.cradle

/**
 * Game mode types
 */
enum class GameMode {
    SINGLEPLAYER,
    MULTIPLAYER,
    UNKNOWN
}

/**
 * Result of mode detection
 */
data class ModeDetectionResult(
    val mode: GameMode,
    val reason: String
)

/**
 * Detects game mode to disable mods for multiplayer
 */
object ModeDetector {
    
    /**
     * Detect game mode from arguments or environment
     * @param args Command line arguments
     * @return Detection result
     */
    fun detect(args: Array<String>): ModeDetectionResult {
        // Check for multiplayer indicators in arguments
        for (arg in args) {
            val lowercased = arg.lowercase()
            if (lowercased.contains("server") || lowercased.contains("multiplayer")) {
                return ModeDetectionResult(
                    mode = GameMode.MULTIPLAYER,
                    reason = "Detected multiplayer argument: $arg"
                )
            }
        }
        
        // Check system property for mode hints
        System.getProperty("cradle.mode")?.let { mode ->
            if (mode.lowercase() == "multiplayer") {
                return ModeDetectionResult(
                    mode = GameMode.MULTIPLAYER,
                    reason = "System property cradle.mode=multiplayer"
                )
            }
        }
        
        // Default to singleplayer for safety
        return ModeDetectionResult(
            mode = GameMode.SINGLEPLAYER,
            reason = "No multiplayer indicators found"
        )
    }
}
