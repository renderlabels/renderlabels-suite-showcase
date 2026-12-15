#include <iostream>
#include <fstream>
#include "renderlabels_zpl.h"

int main() {
    const char* zpl = "^XA^FO40,40^A0N,38,38^FDPHARMA PALLET SSCC-18^FS^FO40,120^BY3^BCN,110,Y,N,N^FD003401234567890123^FS^XZ";
    std::cout << "RenderLabels ZPL C++ Demo v" << rl_zpl_version() << "\n";
    unsigned char* svg = nullptr;
    size_t svg_len = 0;
    if (rl_zpl_render_svg(zpl, 203, 203, 812, 406, &svg, &svg_len) == 0 && svg != nullptr) {
        std::ofstream("label_output.svg", std::ios::binary).write(reinterpret_cast<const char*>(svg), static_cast<std::streamsize>(svg_len));
        std::cout << "Wrote label_output.svg (" << svg_len << " bytes)\n";
        rl_zpl_free_bytes(svg, svg_len);
    }
    return 0;
}
