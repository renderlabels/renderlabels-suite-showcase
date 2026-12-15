#include <stdio.h>
#include <string.h>
#include "cleancharts.h"

int main(void) {
    const char* spec = "{\"type\":\"waterfall\",\"title\":\"EBITDA Bridge Q4 2026 (kEUR)\",\"theme\":\"ibcs\",\"data\":[{\"label\":\"Q3\",\"value\":420,\"kind\":\"total\"},{\"label\":\"Volume\",\"value\":95},{\"label\":\"Costs\",\"value\":-40},{\"label\":\"Q4\",\"value\":475,\"kind\":\"total\"}]}";
    printf("CleanCharts ABI v%s\n", cleancharts_abi_version());
    char* audit = cleancharts_audit_json(spec);
    char* fixed = cleancharts_autofix_json(spec);
    char* svg = cleancharts_render_svg(fixed ? fixed : spec);
    if (audit) { printf("5-Pillar Audit: %s\n", audit); cleancharts_free_string(audit); }
    if (svg) { printf("Rendered IBCS SVG: %zu bytes\n", (size_t)strlen(svg)); cleancharts_free_string(svg); }
    if (fixed) { cleancharts_free_string(fixed); }
    return 0;
}
