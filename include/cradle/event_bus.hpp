#pragma once
#include <string>
#include <functional>
#include <unordered_map>
#include <vector>
#include <mutex>

namespace cradle {

struct Event {
    std::string name;
    std::unordered_map<std::string, std::string> data;
};

class EventBus {
public:
    using Handler = std::function<void(const Event&)>;

    void subscribe(const std::string& name, Handler handler);
    void publish(const Event& e);

private:
    std::mutex mtx_;
    std::unordered_map<std::string, std::vector<Handler>> subs_;
};

} // namespace cradle
