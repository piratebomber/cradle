#pragma once
#include <string>

namespace cradle {

class EventBus;

struct ModInfo {
    std::string id;
    std::string name;
    std::string version;
    std::string author;
};

class ICradleMod {
public:
    virtual ~ICradleMod() = default;
    virtual void onLoad(EventBus& bus) = 0;
    virtual void onUnload() = 0;
    virtual const ModInfo& info() const = 0;
};

// Factory function names expected from a mod DLL
extern "C" {
    typedef cradle::ICradleMod* (*CreateModFn)();
    typedef void (*DestroyModFn)(cradle::ICradleMod*);
}

#ifdef _WIN32
    #define CRADLE_MOD_EXPORT extern "C" __declspec(dllexport)
#else
    #define CRADLE_MOD_EXPORT extern "C"
#endif

} // namespace cradle
