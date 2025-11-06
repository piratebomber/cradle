import Foundation

/// Protocol that all Cradle mods must implement
public protocol CradleMod: AnyObject {
    /// Called when the mod is loaded
    func onLoad(bus: EventBus)
    
    /// Called when the mod is unloaded
    func onUnload()
    
    /// Metadata about this mod
    var info: ModInfo { get }
}
