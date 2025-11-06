#include "mode.hpp"
#include "logger.hpp"
#include <cstdlib>
#include <filesystem>
#include <fstream>
#include <string>
#include <vector>

namespace fs = std::filesystem;

namespace cradle {

static bool hasArg(int argc, char** argv, const std::string& flag) {
    for (int i = 0; i < argc; ++i) {
        if (flag == argv[i]) return true;
    }
    return false;
}

static std::string getEnv(const char* name) {
#ifdef _WIN32
    size_t required = 0;
    getenv_s(&required, nullptr, 0, name);
    if (required == 0) return {};
    std::string value(required, '\0');
    getenv_s(&required, value.data(), required, name);
    if (!value.empty() && value.back() == '\0') value.pop_back();
    return value;
#else
    const char* v = std::getenv(name);
    return v ? std::string(v) : std::string();
#endif
}

ModeResult ModeDetector::detect(int argc, char** argv) {
    // Rule 1: CLI overrides
    if (hasArg(argc, argv, "--force-multiplayer")) {
        return { GameMode::Multiplayer, "--force-multiplayer arg" };
    }
    if (hasArg(argc, argv, "--force-singleplayer")) {
        return { GameMode::Singleplayer, "--force-singleplayer arg" };
    }

    // Rule 2: Environment override
    auto env = getEnv("CRADLE_MODE");
    if (!env.empty()) {
        if (env == "multiplayer") return { GameMode::Multiplayer, "CRADLE_MODE env" };
        if (env == "singleplayer") return { GameMode::Singleplayer, "CRADLE_MODE env" };
    }

    // Rule 3: AppData session file from Launcher (optional)
#ifdef _WIN32
    // %APPDATA%/Cradle/mode/last_session.json
    wchar_t* appDataPathW = nullptr;
    // We avoid shell APIs here; logger knows where to write; also check relative to source dir fallback.
#endif
    // Fallback default: Singleplayer for safety—mods only run in SP
    return { GameMode::Singleplayer, "default-safe" };
}

} // namespace cradle
