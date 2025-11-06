package com.cradle.host

import android.app.Activity
import android.os.Bundle
import android.widget.TextView
import com.cradle.*
import java.io.File

/**
 * Android Cradle Host - loads and runs mods
 */
class MainActivity : Activity() {
    private lateinit var loader: ModLoader
    private lateinit var logText: TextView
    
    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        
        // Create simple UI
        logText = TextView(this)
        logText.text = "Cradle Host (Android)\n"
        setContentView(logText)
        
        // Run host logic
        runHost()
    }
    
    private fun runHost() {
        appendLog("Cradle Host (Android)")
        
        // Detect game mode
        val modeResult = ModeDetector.detect(emptyArray())
        val modeStr = when (modeResult.mode) {
            GameMode.MULTIPLAYER -> "multiplayer"
            GameMode.SINGLEPLAYER -> "singleplayer"
            GameMode.UNKNOWN -> "unknown"
        }
        
        appendLog("Mode detected: $modeStr (${modeResult.reason})")
        
        // Disable mods for multiplayer
        if (modeResult.mode == GameMode.MULTIPLAYER) {
            appendLog("[Cradle] Multiplayer detected. Mods are disabled for online play.")
            return
        }
        
        // Load enabled mods list
        val enabledMods = loadEnabledModsList()
        
        // Initialize mod loader
        loader = ModLoader(this)
        
        // Determine mods directory
        val modsPath = File(filesDir, "mods").absolutePath
        
        appendLog("- Loading mods from $modsPath (mode: $modeStr)")
        
        // Create mods directory if it doesn't exist
        File(modsPath).mkdirs()
        
        // Load mods
        loader.loadMods(modsPath, enabledMods)
        
        // Publish startup event
        loader.bus().publish(Event(name = "startup", data = mapOf("time" to "now")))
        
        appendLog("Host running. Press back to shutdown.")
    }
    
    override fun onDestroy() {
        super.onDestroy()
        
        // Publish shutdown event
        if (::loader.isInitialized) {
            loader.bus().publish(Event(name = "shutdown", data = emptyMap()))
            loader.unloadAll()
        }
        
        appendLog("Shutting down...")
    }
    
    private fun appendLog(message: String) {
        runOnUiThread {
            logText.append("$message\n")
        }
        println(message)
    }
    
    private fun loadEnabledModsList(): Set<String> {
        val enabledMods = mutableSetOf<String>()
        
        // Try to read from app's private storage
        val enabledModsFile = File(filesDir, "enabled_mods.txt")
        
        if (enabledModsFile.exists()) {
            try {
                enabledModsFile.readLines().forEach { line ->
                    val trimmed = line.trim()
                    if (trimmed.isNotEmpty()) {
                        enabledMods.add(trimmed)
                    }
                }
            } catch (e: Exception) {
                println("[Cradle] Error reading enabled_mods.txt: ${e.message}")
            }
        }
        
        return enabledMods
    }
}
