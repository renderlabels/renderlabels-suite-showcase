#include <iostream>
#include "cleanslides.h"

int main() {
    CsBytes pptx = cleanslides_create_demo_pptx();
    CsBytes pdf = cleanslides_render_pdf(pptx.ptr, pptx.len, 2, 0);
    std::cout << "CleanSlides C++ PDF/UA-1 Slides: " << pdf.len << " bytes\n";
    cleanslides_free_bytes(pdf);
    cleanslides_free_bytes(pptx);
    return 0;
}
