#include <iostream>
#include <string>
#include "rendercode.h"

int main() {
    const std::string epc = "BCD\n002\n1\nSCT\nCOBADEFFXXX\nDemo Supplier GmbH\nDE89370400440532013000\nEUR990.00\n\nINV-2026-0001";
    RenderCodeOptions opts{2, -1, 0, 3, 4, 300, 0, 0, 0};
    auto* h = rendercode_encode(RENDERCODE_EPC_QR, reinterpret_cast<const uint8_t*>(epc.data()), epc.size(), &opts);
    if (!h) { std::cerr << rendercode_last_error() << "\n"; return 1; }
    auto svg = rendercode_render_svg(h);
    std::cout << "RenderCode EPC-QR SVG: " << svg.len << " bytes (status=" << svg.status << ")\n";
    rendercode_free_buffer(svg);
    rendercode_free_handle(h);
    return 0;
}
