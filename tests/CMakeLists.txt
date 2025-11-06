cmake_minimum_required(VERSION 3.20)
project(cradle_tests CXX)

include(FetchContent)
FetchContent_Declare(
  googletest
  URL https://github.com/google/googletest/archive/refs/tags/v1.14.0.zip
)
set(gtest_force_shared_crt ON CACHE BOOL "" FORCE)
FetchContent_MakeAvailable(googletest)

add_executable(cradle_tests
  test_event_bus.cpp
)

target_include_directories(cradle_tests PRIVATE ${CMAKE_SOURCE_DIR}/../include)

target_link_libraries(cradle_tests PRIVATE gtest gtest_main)

include(GoogleTest)
gtest_discover_tests(cradle_tests)
