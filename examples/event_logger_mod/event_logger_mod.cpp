#include "cradle/mod.hpp"
#include "cradle/event_bus.hpp"
#include <iostream>

using namespace cradle;

class EventLoggerMod : public ICradleMod {
public:
    EventLoggerMod() {
        info_.id = "event_logger_mod";
        info_.name = "Event Logger Mod";
        info_.version = "0.1.0";
        info_.author = "Cradle";
    }

    void onLoad(EventBus& bus) override {
        bus.subscribe("startup", [this](const Event&) {
            std::cout << "[event_logger] startup received\n";
        });
        bus.subscribe("shutdown", [this](const Event&) {
            std::cout << "[event_logger] shutdown received\n";
        });
        std::cout << "[event_logger] Loaded." << std::endl;
    }

    void onUnload() override {
        std::cout << "[event_logger] Unloaded." << std::endl;
    }

    const ModInfo& info() const override { return info_; }

private:
    ModInfo info_{};
};

CRADLE_MOD_EXPORT ICradleMod* CreateMod() { return new EventLoggerMod(); }
CRADLE_MOD_EXPORT void DestroyMod(ICradleMod* m) { delete m; }
