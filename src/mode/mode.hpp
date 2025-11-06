#pragma once
#include <string>

namespace cradle {

enum class GameMode { Unknown, Singleplayer, Multiplayer };

struct ModeResult {
    GameMode mode{GameMode::Unknown};
    std::string reason;
};

class ModeDetector {
public:
    // Best-effort detection; does not interact with the game binary.
    static ModeResult detect(int argc, char** argv);
};

} // namespace cradle
