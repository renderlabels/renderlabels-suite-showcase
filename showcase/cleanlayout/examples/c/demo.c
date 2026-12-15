#include <stdio.h>
#include <string.h>
#include "cleanlayout.h"

int main(void) {
    const char* graph =
        "{\"schemaVersion\":\"1.0\",\"options\":{\"direction\":\"LR\",\"profile\":\"balanced\",\"edgeRoutingStyle\":\"roundedOrthogonal\"},"
        "\"nodes\":[{\"id\":\"a\",\"label\":\"Trigger\",\"width\":120,\"height\":70,\"ports\":[{\"id\":\"a.out\",\"side\":\"E\",\"offset\":{\"x\":120,\"y\":35}}]},"
        "{\"id\":\"b\",\"label\":\"Orchestrator\",\"width\":150,\"height\":90,\"ports\":[{\"id\":\"b.in\",\"side\":\"W\",\"offset\":{\"x\":0,\"y\":45}},{\"id\":\"b.out\",\"side\":\"E\",\"offset\":{\"x\":150,\"y\":45}}]},"
        "{\"id\":\"c\",\"label\":\"Verifier\",\"width\":120,\"height\":70,\"ports\":[{\"id\":\"c.in\",\"side\":\"W\",\"offset\":{\"x\":0,\"y\":35}},{\"id\":\"c.out\",\"side\":\"E\",\"offset\":{\"x\":120,\"y\":35}}]}],"
        "\"edges\":[{\"id\":\"ab\",\"source\":{\"node\":\"a\",\"port\":\"a.out\"},\"target\":{\"node\":\"b\",\"port\":\"b.in\"}},"
        "{\"id\":\"bc\",\"source\":{\"node\":\"b\",\"port\":\"b.out\"},\"target\":{\"node\":\"c\",\"port\":\"c.in\"}},"
        "{\"id\":\"cb\",\"source\":{\"node\":\"c\",\"port\":\"c.out\"},\"target\":{\"node\":\"b\",\"port\":\"b.in\"},\"label\":\"retry\"}]}";

    printf("CleanLayout ABI v%s\n", cl_api_version());
    char* val = cl_validate_json(graph);
    char* svg = cl_layout_svg(graph);
    if (val) { printf("VAL-001..VAL-012 Report: %s\n", val); cl_free_string(val); }
    if (svg) { printf("Rendered SVG: %zu bytes\n", strlen(svg)); cl_free_string(svg); }
    return 0;
}
