#include <stdio.h>
#include <stdlib.h>
#include "renderlabels_zpl.h"

int main(void) {
    const char* zpl =
        "^XA^PW812^LL1218"
        "^FO40,40^A0N,42,42^FDRENDERLABELS 3PL LOGISTICS^FS"
        "^FO40,110^GB730,3,3^FS"
        "^FO40,140^A0N,28,28^FDSHIP TO: DEMO WAREHOUSE GMBH^FS"
        "^FO40,220^BY3^BCN,120,Y,N,N^FD003401234567890123^FS"
        "^FO540,210^BQN,2,6^FDQA,https://renderlabels.com/zpl-sdk/^FS^XZ";

    printf("RenderLabels ZPL Engine v%s\n", rl_zpl_version());

    unsigned char *png = NULL, *svg = NULL, *pdf = NULL;
    size_t png_len = 0, svg_len = 0, pdf_len = 0;

    if (rl_zpl_render_png(zpl, 203, 300, 812, 1218, &png, &png_len) == 0) {
        printf("Rendered 300 DPI PNG: %zu bytes\n", png_len);
        rl_zpl_free_bytes(png, png_len);
    }
    if (rl_zpl_render_svg(zpl, 203, 203, 812, 1218, &svg, &svg_len) == 0) {
        printf("Rendered Vector SVG: %zu bytes\n", svg_len);
        rl_zpl_free_bytes(svg, svg_len);
    }
    if (rl_zpl_render_pdf(zpl, 203, 300, 812, 1218, &pdf, &pdf_len) == 0) {
        printf("Rendered ISO 32000-2 PDF: %zu bytes\n", pdf_len);
        rl_zpl_free_bytes(pdf, pdf_len);
    }
    return 0;
}
