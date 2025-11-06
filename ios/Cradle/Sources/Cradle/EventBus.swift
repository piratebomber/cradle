import Foundation

/// An event that can be published on the EventBus
public struct Event {
    public let name: String
    public let data: [String: String]
    
    public init(name: String, data: [String: String] = [:]) {
        self.name = name
        self.data = data
    }
}

/// EventBus for pub/sub pattern between host and mods
public class EventBus {
    public typealias Handler = (Event) -> Void
    
    private var subscribers: [String: [Handler]] = [:]
    private let lock = NSLock()
    
    public init() {}
    
    /// Subscribe to an event with a handler
    public func subscribe(to eventName: String, handler: @escaping Handler) {
        lock.lock()
        defer { lock.unlock() }
        
        if subscribers[eventName] == nil {
            subscribers[eventName] = []
        }
        subscribers[eventName]?.append(handler)
    }
    
    /// Publish an event to all subscribers
    public func publish(_ event: Event) {
        lock.lock()
        let handlers = subscribers[event.name] ?? []
        lock.unlock()
        
        for handler in handlers {
            handler(event)
        }
    }
}
