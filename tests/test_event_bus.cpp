#include <gtest/gtest.h>
#include "cradle/event_bus.hpp"

TEST(EventBus, PublishesAndReceives) {
    cradle::EventBus bus;
    int counter = 0;
    bus.subscribe("ping", [&](const cradle::Event& e){ counter++; });
    bus.publish({ .name = "ping", .data = {} });
    EXPECT_EQ(counter, 1);
}
