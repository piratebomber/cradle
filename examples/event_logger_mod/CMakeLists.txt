# CMake for event_logger_mod
cmake_minimum_required(VERSION 3.20)

project(event_logger_mod LANGUAGES CXX)

add_library(event_logger_mod SHARED
    event_logger_mod.cpp
)

target_include_directories(event_logger_mod PRIVATE
    ${CMAKE_SOURCE_DIR}/include
)

set_target_properties(event_logger_mod PROPERTIES
    RUNTIME_OUTPUT_DIRECTORY ${CRADLE_MODS_DIR}
    OUTPUT_NAME "event_logger_mod"
)
