# CMake for example hello_mod
cmake_minimum_required(VERSION 3.20)

project(hello_mod LANGUAGES CXX)

add_library(hello_mod SHARED
    hello_mod.cpp
)

target_include_directories(hello_mod PRIVATE
    ${CMAKE_SOURCE_DIR}/include
)

target_compile_definitions(hello_mod PRIVATE -DCRADLE_BUILDING_MOD)

# Output the built DLL directly to the mods/ folder at repo root
set_target_properties(hello_mod PROPERTIES
    RUNTIME_OUTPUT_DIRECTORY ${CRADLE_MODS_DIR}
    OUTPUT_NAME "hello_mod"
)

# Link with nothing extra — purely header-based API
