#include <stdio.h>
#include <string.h>
#include "rendercode.h"

int main(void) {
    const char* gs1 = "(01)04012345678901(17)281231(10)BATCH42";
    RenderCodeOptions opts = {0, -1, 0, 3, 4, 300, 0, 0, 1};
    printf("RenderCode v%s (%u symbologies)\n", rendercode_version(), rendercode_symbology_count());

    RenderCodeHandle* h = rendercode_encode(RENDERCODE_GS1_DATAMATRIX, (const uint8_t*)gs1, strlen(gs1), &opts);
    if (!h) { fprintf(stderr, "Error: %s\n", rendercode_last_error()); return 1; }

    RenderCodeQuality q;
    if (rendercode_audit_quality(h, &q) == 0) {
        printf("ISO Quality Grade: %c (%.2f) | Quiet Zone OK: %u | Size: %.1fx%.1f mm\n",
               q.grade_letter, q.grade_numeric, q.quiet_zone_ok, q.symbol_width_mm, q.symbol_height_mm);
    }
    RenderCodeBuffer svg = rendercode_render_svg(h);
    if (svg.status == 0) { printf("SVG: %zu bytes\n", svg.len); rendercode_free_buffer(svg); }
    RenderCodeBuffer zpl = rendercode_render_zpl(h, 40, 40);
    if (zpl.status == 0) { printf("ZPL: %zu bytes\n", zpl.len); rendercode_free_buffer(zpl); }

    rendercode_free_handle(h);
    return 0;
}
