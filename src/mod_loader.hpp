#pragma once
#include "cradle/mod.hpp"
#include "cradle/event_bus.hpp"
#include <filesystem>
#include <string>
#include <vector>
#include <unordered_set>

#ifdef _WIN32
#include <windows.h>
#endif

namespace cradle {

struct LoadedMod {
#ifdef _WIN32
    HMODULE handle{nullptr};
#else
    void* handle{nullptr};
#endif
    CreateModFn create{nullptr};
    DestroyModFn destroy{nullptr};
    ICradleMod* instance{nullptr};
};

class ModLoader {
public:
    ModLoader() = default;
    ~ModLoader();

    // Load all DLLs in modsDir whose base name is in enabled set (if enabled is empty, load all)
    std::vector<LoadedMod> loadModsFrom(const std::filesystem::path& modsDir,
                                        const std::unordered_set<std::string>& enabled);

    // Unload previously loaded mods in reverse order
    void unloadAll();

    EventBus& bus() { return bus_; }

private:
    std::vector<LoadedMod> mods_;
    EventBus bus_;
};

} // namespace cradle
