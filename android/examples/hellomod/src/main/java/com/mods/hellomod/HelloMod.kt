package com.mods.hellomod

import com.cradle.*

/**
 * Example mod demonstrating the Cradle Android API
 */
class HelloMod : CradleMod {
    override val info = ModInfo(
        id = "hello_mod",
        name = "Hello Mod",
        version = "0.1.0",
        author = "Cradle"
    )
    
    override fun onLoad(bus: EventBus) {
        bus.subscribe("startup") { event ->
            println("[HelloMod] Hello from startup!")
        }
        
        bus.subscribe("shutdown") { event ->
            println("[HelloMod] Goodbye on shutdown!")
        }
        
        println("[HelloMod] Loaded.")
    }
    
    override fun onUnload() {
        println("[HelloMod] Unloaded.")
    }
}
