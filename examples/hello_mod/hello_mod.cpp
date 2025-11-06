#include "cradle/mod.hpp"
#include "cradle/event_bus.hpp"
#include <iostream>
#include <memory>

using namespace cradle;

class HelloMod : public ICradleMod {
public:
    HelloMod() {
        info_.id = "hello_mod";
        info_.name = "Hello Mod";
        info_.version = "0.1.0";
        info_.author = "Cradle";
    }

    void onLoad(EventBus& bus) override {
        bus.subscribe("startup", [this](const Event&) {
            std::cout << "[hello_mod] Hello from startup!\n";
        });
        bus.subscribe("shutdown", [this](const Event&) {
            std::cout << "[hello_mod] Goodbye on shutdown!\n";
        });
        std::cout << "[hello_mod] Loaded." << std::endl;
    }

    void onUnload() override {
        std::cout << "[hello_mod] Unloaded." << std::endl;
    }

    const ModInfo& info() const override { return info_; }

private:
    ModInfo info_{};
};

// Exported factory functions
CRADLE_MOD_EXPORT ICradleMod* CreateMod() {
    try {
        return new HelloMod();
    } catch (...) {
        return nullptr;
    }
}

CRADLE_MOD_EXPORT void DestroyMod(ICradleMod* m) {
    delete m;
}
