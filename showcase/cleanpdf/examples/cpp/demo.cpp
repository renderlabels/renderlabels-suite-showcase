#include <iostream>
#include <fstream>
#include "cleanpdf.h"

int main() {
    CleanPdfBuilder* b = cleanpdf_builder_new();
    cleanpdf_builder_set_metadata(b, "C++ PDF 2.0 Demo", "Demo Corp", "CleanPDF 1.0");
    cleanpdf_builder_add_page(b, 595.28, 841.89);
    cleanpdf_builder_draw_text(b, 0, "Helvetica-Bold", 16.0, 50, 780, 0.05, 0.25, 0.5, "CleanPDF 1.0 — Zero-Dependency C++ Builder");
    CleanPdfBuffer out = cleanpdf_builder_build(b, 1);
    std::ofstream("cleanpdf_demo.pdf", std::ios::binary).write(reinterpret_cast<const char*>(out.data), static_cast<std::streamsize>(out.len));
    std::cout << "Wrote cleanpdf_demo.pdf (" << out.len << " bytes)\n";
    cleanpdf_free_buffer(out);
    cleanpdf_builder_free(b);
    return 0;
}
