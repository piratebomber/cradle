#include "mod_loader.hpp"
#include <iostream>
#include <filesystem>

namespace fs = std::filesystem;

namespace cradle {

static std::string baseNameNoExt(const fs::path& p) {
    auto stem = p.stem().u8string();
    return std::string(stem.begin(), stem.end());
}

std::vector<LoadedMod> ModLoader::loadModsFrom(const fs::path& modsDir,
                                               const std::unordered_set<std::string>& enabled) {
    unloadAll();

    if (!fs::exists(modsDir)) {
        std::cerr << "[cradle] Mods directory not found: " << modsDir.u8string() << "\n";
        return mods_;
    }

    for (auto& entry : fs::directory_iterator(modsDir)) {
        if (!entry.is_regular_file()) continue;
        auto path = entry.path();
#ifdef _WIN32
        if (path.extension() != ".dll") continue;
#else
        if (path.extension() != ".so" && path.extension() != ".dylib") continue;
#endif
        auto name = baseNameNoExt(path);
        if (!enabled.empty() && !enabled.contains(name)) continue;

#ifdef _WIN32
        HMODULE h = ::LoadLibraryW(path.wstring().c_str());
        if (!h) {
            std::cerr << "[cradle] Failed to load mod DLL: " << path.u8string() << "\n";
            continue;
        }
        auto create = reinterpret_cast<CreateModFn>(GetProcAddress(h, "CreateMod"));
        auto destroy = reinterpret_cast<DestroyModFn>(GetProcAddress(h, "DestroyMod"));
        if (!create || !destroy) {
            std::cerr << "[cradle] Missing CreateMod/DestroyMod in: " << path.u8string() << "\n";
            FreeLibrary(h);
            continue;
        }
        ICradleMod* mod = nullptr;
        try {
            mod = create();
        } catch (...) {
            std::cerr << "[cradle] Exception creating mod: " << name << "\n";
            FreeLibrary(h);
            continue;
        }
        try {
            mod->onLoad(bus_);
        } catch (...) {
            std::cerr << "[cradle] Exception in onLoad: " << name << "\n";
        }
        LoadedMod lm;
        lm.handle = h;
        lm.create = create;
        lm.destroy = destroy;
        lm.instance = mod;
        std::cout << "[cradle] Loaded mod: " << mod->info().name << " (" << mod->info().id << ")\n";
        mods_.push_back(lm);
#else
        // Non-Windows not implemented in this scaffold
#endif
    }

    return mods_;
}

void ModLoader::unloadAll() {
#ifdef _WIN32
    for (auto it = mods_.rbegin(); it != mods_.rend(); ++it) {
        auto& lm = *it;
        if (lm.instance && lm.destroy) {
            try { lm.instance->onUnload(); } catch (...) {}
            try { lm.destroy(lm.instance); } catch (...) {}
        }
        if (lm.handle) {
            FreeLibrary(lm.handle);
        }
    }
#endif
    mods_.clear();
}

ModLoader::~ModLoader() {
    unloadAll();
}

} // namespace cradle
