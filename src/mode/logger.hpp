#pragma once
#include <string>
#include <filesystem>
#include <vector>

namespace cradle {

// Writes session logs under <source>/src/mode/log as requested.
class ModeLogger {
public:
    static std::filesystem::path logRoot();
    static std::filesystem::path writeSessionJson(const std::string& mode, const std::string& reason);
    static std::filesystem::path writeSessionCpp(const std::string& mode, const std::string& reason);
};

} // namespace cradle
