#include "cradle/event_bus.hpp"
#include <utility>

namespace cradle {

void EventBus::subscribe(const std::string& name, Handler handler) {
    std::lock_guard<std::mutex> lock(mtx_);
    subs_[name].push_back(std::move(handler));
}

void EventBus::publish(const Event& e) {
    std::vector<Handler> handlers;
    {
        std::lock_guard<std::mutex> lock(mtx_);
        auto it = subs_.find(e.name);
        if (it != subs_.end()) {
            handlers = it->second; // copy handlers to call without lock
        }
    }
    for (auto& h : handlers) {
        h(e);
    }
}

} // namespace cradle
