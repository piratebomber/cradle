package com.cradle

import java.util.concurrent.ConcurrentHashMap
import java.util.concurrent.CopyOnWriteArrayList

/**
 * An event that can be published on the EventBus
 */
data class Event(
    val name: String,
    val data: Map<String, String> = emptyMap()
)

/**
 * EventBus for pub/sub pattern between host and mods
 */
class EventBus {
    typealias Handler = (Event) -> Unit
    
    private val subscribers = ConcurrentHashMap<String, CopyOnWriteArrayList<Handler>>()
    
    /**
     * Subscribe to an event with a handler
     */
    fun subscribe(eventName: String, handler: Handler) {
        subscribers.computeIfAbsent(eventName) { CopyOnWriteArrayList() }.add(handler)
    }
    
    /**
     * Publish an event to all subscribers
     */
    fun publish(event: Event) {
        subscribers[event.name]?.forEach { handler ->
            try {
                handler(event)
            } catch (e: Exception) {
                System.err.println("[Cradle] Error in event handler for ${event.name}: ${e.message}")
                e.printStackTrace()
            }
        }
    }
}
