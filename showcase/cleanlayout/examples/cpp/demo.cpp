#include <iostream>
#include <memory>
#include <string>
#include "cleanlayout.h"

struct ClFree { void operator()(char* p) const noexcept { cl_free_string(p); } };

int main() {
    const std::string graph = R"({"schemaVersion":"1.0","options":{"direction":"LR","edgeRoutingStyle":"roundedOrthogonal"},"nodes":[{"id":"a","width":120,"height":60},{"id":"b","width":140,"height":80}],"edges":[{"id":"e1","source":"a","target":"b","label":"flow"}]})";
    std::unique_ptr<char, ClFree> svg(cl_layout_svg(graph.c_str()));
    std::unique_ptr<char, ClFree> exp(cl_explain_json(graph.c_str()));
    std::cout << "CleanLayout C++ v" << cl_api_version() << " | SVG=" << (svg ? std::string(svg.get()).size() : 0) << "B | Explain=" << (exp ? exp.get() : "") << "\n";
    return 0;
}
