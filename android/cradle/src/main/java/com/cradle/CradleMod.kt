package com.cradle

/**
 * Interface that all Cradle mods must implement
 */
interface CradleMod {
    /**
     * Called when the mod is loaded
     */
    fun onLoad(bus: EventBus)
    
    /**
     * Called when the mod is unloaded
     */
    fun onUnload()
    
    /**
     * Metadata about this mod
     */
    val info: ModInfo
}
