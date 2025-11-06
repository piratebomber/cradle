cmake_minimum_required(VERSION 3.20)
project(cradle VERSION 0.1.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Output directories
set(CRADLE_ROOT ${CMAKE_SOURCE_DIR})
set(CRADLE_MODS_DIR ${CRADLE_ROOT}/mods)
file(MAKE_DIRECTORY ${CRADLE_MODS_DIR})

# Core library
add_library(cradle_core STATIC
    src/event_bus.cpp
    src/mod_loader.cpp
    src/mode/mode.cpp
    src/mode/logger.cpp
)

target_include_directories(cradle_core PUBLIC
    ${CMAKE_SOURCE_DIR}/include
)

# Expose source dir to runtime so logger writes to src/mode/log
if (WIN32)
    string(REPLACE "/" "\\\\" CRADLE_SRC_DIR_ESC "${CMAKE_SOURCE_DIR}")
    target_compile_definitions(cradle_core PUBLIC CRADLE_SOURCE_DIR_W=L"${CRADLE_SRC_DIR_ESC}" CRADLE_SOURCE_DIR="${CMAKE_SOURCE_DIR}")
else()
    target_compile_definitions(cradle_core PUBLIC CRADLE_SOURCE_DIR="${CMAKE_SOURCE_DIR}")
endif()

if(WIN32)
    target_compile_definitions(cradle_core PUBLIC -DUNICODE -D_UNICODE)
endif()

# Host executable
add_executable(cradle_host
    src/cradle_host.cpp
)

set_target_properties(cradle_host PROPERTIES
    RUNTIME_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/bin
)

target_link_libraries(cradle_host PRIVATE cradle_core)

# Example mods
add_subdirectory(examples/hello_mod)
add_subdirectory(examples/event_logger_mod)

# Tests (optional)
if (EXISTS ${CMAKE_SOURCE_DIR}/tests/CMakeLists.txt)
  enable_testing()
  add_subdirectory(tests)
endif()
