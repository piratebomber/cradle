import Foundation

/// Loads and manages mods
public class ModLoader {
    private var loadedMods: [(mod: CradleMod, className: String)] = []
    private let eventBus = EventBus()
    
    public init() {}
    
    /// Get the shared EventBus
    public func bus() -> EventBus {
        return eventBus
    }
    
    /// Load mods from a directory
    /// - Parameters:
    ///   - modsPath: Path to directory containing mod bundles (.framework or .dylib)
    ///   - enabledMods: Set of mod names to load (empty = load all)
    /// - Returns: Array of loaded mods
    @discardableResult
    public func loadMods(from modsPath: String, enabled enabledMods: Set<String> = []) -> [(mod: CradleMod, className: String)] {
        unloadAll()
        
        let fileManager = FileManager.default
        let modsURL = URL(fileURLWithPath: modsPath)
        
        guard let contents = try? fileManager.contentsOfDirectory(at: modsURL, includingPropertiesForKeys: nil) else {
            print("[Cradle] Mods directory not found: \(modsPath)")
            return loadedMods
        }
        
        for url in contents {
            // Support both .framework bundles and .dylib files
            if url.pathExtension == "framework" {
                loadFrameworkMod(at: url, enabled: enabledMods)
            } else if url.pathExtension == "dylib" {
                loadDylibMod(at: url, enabled: enabledMods)
            }
        }
        
        return loadedMods
    }
    
    private func loadFrameworkMod(at url: URL, enabled enabledMods: Set<String>) {
        let modName = url.deletingPathExtension().lastPathComponent
        
        if !enabledMods.isEmpty && !enabledMods.contains(modName) {
            return
        }
        
        guard let bundle = Bundle(url: url) else {
            print("[Cradle] Failed to load bundle: \(url.path)")
            return
        }
        
        guard bundle.load() else {
            print("[Cradle] Failed to load framework: \(url.path)")
            return
        }
        
        // Try to instantiate the mod class
        // Convention: framework name + "Mod" (e.g., HelloMod for Hello.framework)
        let className = "\(modName).\(modName)Mod"
        loadModClass(className: className, bundle: bundle)
    }
    
    private func loadDylibMod(at url: URL, enabled enabledMods: Set<String>) {
        let modName = url.deletingPathExtension().lastPathComponent
        
        if !enabledMods.isEmpty && !enabledMods.contains(modName) {
            return
        }
        
        // For dylib, use dlopen
        guard let handle = dlopen(url.path, RTLD_NOW) else {
            print("[Cradle] Failed to load dylib: \(url.path)")
            return
        }
        
        // Try to get the mod class name from the dylib
        // Convention: same as framework
        let className = modName + "Mod"
        loadModClass(className: className, bundle: nil)
        
        // Note: We're not storing the handle, so it won't be dlclose'd
        // In a production system, you'd want to track these
    }
    
    private func loadModClass(className: String, bundle: Bundle?) {
        guard let modClass = NSClassFromString(className) as? CradleMod.Type else {
            print("[Cradle] Mod class not found or doesn't conform to CradleMod: \(className)")
            return
        }
        
        let modInstance = modClass.init()
        
        do {
            modInstance.onLoad(bus: eventBus)
            loadedMods.append((mod: modInstance, className: className))
            print("[Cradle] Loaded mod: \(modInstance.info.name) (\(modInstance.info.id))")
        } catch {
            print("[Cradle] Error loading mod \(className): \(error)")
        }
    }
    
    /// Unload all loaded mods
    public func unloadAll() {
        for (mod, _) in loadedMods.reversed() {
            do {
                mod.onUnload()
            } catch {
                print("[Cradle] Error unloading mod: \(error)")
            }
        }
        loadedMods.removeAll()
    }
    
    deinit {
        unloadAll()
    }
}
