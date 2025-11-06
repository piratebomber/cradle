import Foundation

/// Metadata about a mod
public struct ModInfo {
    public let id: String
    public let name: String
    public let version: String
    public let author: String
    
    public init(id: String, name: String, version: String, author: String) {
        self.id = id
        self.name = name
        self.version = version
        self.author = author
    }
}
