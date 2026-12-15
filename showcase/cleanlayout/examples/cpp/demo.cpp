#include <iostream>
#include <memory>
#include <string>
#include "cleanlayout.h"

struct ClFree { void operator()(char* p) const noexcept { cl_free_string(p); } };
struct ClSessFree { void operator()(ClSession* s) const noexcept { cl_session_destroy(s); } };

static void cpp_event_cb(uint32_t code, const char* json, void* ud) {
    auto* count = static_cast<int*>(ud);
    (*count)++;
    std::cout << "[C++ Event #" << *count << " code=" << code << "] " << json << "\n";
}

int main() {
    const std::string graph = R"JSON({"schemaVersion":"1.0","options":{"direction":"LR","edgeRoutingStyle":"roundedOrthogonal"},"nodes":[{"id":"a","label":"Ingest","width":120,"height":60},{"id":"b","label":"Store","width":140,"height":80}],"edges":[{"id":"e1","source":"a","target":"b","label":"flow"}]})JSON";
    std::unique_ptr<ClSession, ClSessFree> sess(cl_session_create(graph.c_str()));
    int events = 0;
    cl_session_set_event_callback(sess.get(), cpp_event_cb, &events);
    cl_session_set_property(sess.get(), "node", "b", "shape", "cylinder");
    cl_session_set_property(sess.get(), "graph", "graph", "theme", "dark");
    cl_session_move_node(sess.get(), "a", 30.0, 50.0);
    std::unique_ptr<char, ClFree> svg(cl_session_render_svg(sess.get()));
    std::cout << "CleanLayout C++ v" << cl_api_version() << " | SVG=" << (svg ? std::string(svg.get()).size() : 0) << "B | Events=" << events << "\n";
    return 0;
}
