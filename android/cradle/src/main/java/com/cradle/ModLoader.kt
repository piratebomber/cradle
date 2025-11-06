package com.cradle

import dalvik.system.DexClassLoader
import java.io.File

/**
 * Loads and manages mods
 */
class ModLoader(private val context: android.content.Context? = null) {
    private val loadedMods = mutableListOf<CradleMod>()
    private val eventBus = EventBus()
    
    /**
     * Get the shared EventBus
     */
    fun bus(): EventBus = eventBus
    
    /**
     * Load mods from a directory
     * @param modsPath Path to directory containing mod .jar/.apk/.dex files
     * @param enabledMods Set of mod class names to load (empty = load all)
     * @return List of loaded mods
     */
    fun loadMods(modsPath: String, enabledMods: Set<String> = emptySet()): List<CradleMod> {
        unloadAll()
        
        val modsDir = File(modsPath)
        if (!modsDir.exists() || !modsDir.isDirectory) {
            println("[Cradle] Mods directory not found: $modsPath")
            return loadedMods
        }
        
        val modFiles = modsDir.listFiles { file ->
            file.extension in listOf("jar", "apk", "dex")
        } ?: emptyArray()
        
        for (modFile in modFiles) {
            val modName = modFile.nameWithoutExtension
            
            if (enabledMods.isNotEmpty() && !enabledMods.contains(modName)) {
                continue
            }
            
            loadModFile(modFile, modName)
        }
        
        return loadedMods
    }
    
    private fun loadModFile(modFile: File, modName: String) {
        try {
            // Set up DexClassLoader
            val optimizedDir = context?.cacheDir ?: File(System.getProperty("java.io.tmpdir"))
            val classLoader = DexClassLoader(
                modFile.absolutePath,
                optimizedDir.absolutePath,
                null,
                this.javaClass.classLoader
            )
            
            // Try to load the mod class
            // Convention: com.mods.<modname>.<ModName>Mod
            val modClassName = "com.mods.${modName.lowercase()}.${modName}Mod"
            
            val modClass = try {
                classLoader.loadClass(modClassName)
            } catch (e: ClassNotFoundException) {
                // Try alternative naming: just the file name as class
                try {
                    classLoader.loadClass(modName)
                } catch (e2: ClassNotFoundException) {
                    println("[Cradle] Mod class not found: $modClassName or $modName")
                    return
                }
            }
            
            // Check if it implements CradleMod
            if (!CradleMod::class.java.isAssignableFrom(modClass)) {
                println("[Cradle] Class $modClassName doesn't implement CradleMod")
                return
            }
            
            // Instantiate the mod
            @Suppress("UNCHECKED_CAST")
            val modInstance = modClass.getDeclaredConstructor().newInstance() as CradleMod
            
            // Load the mod
            modInstance.onLoad(eventBus)
            loadedMods.add(modInstance)
            
            println("[Cradle] Loaded mod: ${modInstance.info.name} (${modInstance.info.id})")
            
        } catch (e: Exception) {
            println("[Cradle] Error loading mod from ${modFile.name}: ${e.message}")
            e.printStackTrace()
        }
    }
    
    /**
     * Unload all loaded mods
     */
    fun unloadAll() {
        for (mod in loadedMods.reversed()) {
            try {
                mod.onUnload()
            } catch (e: Exception) {
                println("[Cradle] Error unloading mod: ${e.message}")
                e.printStackTrace()
            }
        }
        loadedMods.clear()
    }
    
    /**
     * Cleanup when ModLoader is destroyed
     */
    protected fun finalize() {
        unloadAll()
    }
}
