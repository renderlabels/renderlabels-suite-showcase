#include <stdio.h>
#include "cleanslides.h"

int main(void) {
    CsBytes pptx = cleanslides_create_demo_pptx();
    if (pptx.ptr && pptx.len > 0) {
        CsBytes pdfua = cleanslides_render_pdf(pptx.ptr, pptx.len, 2, 3); /* 2=PDF/UA-1, 3=Handout 4-up */
        char* svg = cleanslides_render_slide_svg(pptx.ptr, pptx.len, 0);
        printf("CleanSlides PPTX (%zu B) -> PDF/UA-1 4-Up Handout (%zu B)\n", pptx.len, pdfua.len);
        if (svg) { cleanslides_free_str(svg); }
        cleanslides_free_bytes(pdfua);
        cleanslides_free_bytes(pptx);
    }
    return 0;
}
