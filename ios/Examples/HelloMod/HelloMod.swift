import Foundation
import Cradle

/// Example mod demonstrating the Cradle iOS API
@objc public class HelloMod: NSObject, CradleMod {
    private let modInfo = ModInfo(
        id: "hello_mod",
        name: "Hello Mod",
        version: "0.1.0",
        author: "Cradle"
    )
    
    public var info: ModInfo {
        return modInfo
    }
    
    public required override init() {
        super.init()
    }
    
    public func onLoad(bus: EventBus) {
        bus.subscribe(to: "startup") { event in
            print("[HelloMod] Hello from startup!")
        }
        
        bus.subscribe(to: "shutdown") { event in
            print("[HelloMod] Goodbye on shutdown!")
        }
        
        print("[HelloMod] Loaded.")
    }
    
    public func onUnload() {
        print("[HelloMod] Unloaded.")
    }
}
