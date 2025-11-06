#include "mod_loader.hpp"
#include "mode/mode.hpp"
#include "mode/logger.hpp"
#include <iostream>
#include <fstream>
#include <filesystem>
#include <string>
#include <unordered_set>
#ifdef _WIN32
#include <shlobj.h>
#pragma comment(lib, "Shell32.lib")
#endif

namespace fs = std::filesystem;

using namespace std::string_literals;

namespace cradle {

static std::wstring getAppDataRoamingW() {
#ifdef _WIN32
    PWSTR path = nullptr;
    if (SUCCEEDED(SHGetKnownFolderPath(FOLDERID_RoamingAppData, 0, NULL, &path))) {
        std::wstring result(path);
        CoTaskMemFree(path);
        return result;
    }
#endif
    return L"";
}

static std::unordered_set<std::string> readEnabledModsList() {
    std::unordered_set<std::string> enabled;
#ifdef _WIN32
    auto appdata = getAppDataRoamingW();
    if (!appdata.empty()) {
        fs::path p = fs::path(appdata) / L"Cradle" / L"enabled_mods.txt";
        std::error_code ec;
        if (fs::exists(p, ec)) {
            std::ifstream in(p);
            std::string line;
            while (std::getline(in, line)) {
                if (!line.empty()) enabled.insert(line);
            }
        }
    }
#endif
    return enabled;
}

int main(int argc, char** argv) {
    std::cout << "Cradle Host" << "\n";

    // Detect mode first
    auto mr = ModeDetector::detect(argc, argv);
    std::string modeStr = (mr.mode == GameMode::Multiplayer ? "multiplayer" : (mr.mode == GameMode::Singleplayer ? "singleplayer" : "unknown"));
    ModeLogger::writeSessionJson(modeStr, mr.reason);
    ModeLogger::writeSessionCpp(modeStr, mr.reason);

    if (mr.mode == GameMode::Multiplayer) {
        std::cout << "[cradle] Multiplayer detected (" << mr.reason << "). Mods are disabled for online play." << std::endl;
        return 0;
    }

    std::cout << "- Loading mods from ./mods (mode: " << modeStr << ")" << "\n";

    ModLoader loader;

    auto enabled = readEnabledModsList();
    fs::path modsDir = fs::current_path() / "mods";

    loader.loadModsFrom(modsDir, enabled);

    loader.bus().publish({ .name = "startup", .data = { {"time", "now"} } });

    std::cout << "Press Enter to shutdown..." << std::endl;
    std::cin.get();

    loader.bus().publish({ .name = "shutdown", .data = {} });
    // Destructor unloads mods
    return 0;
}
