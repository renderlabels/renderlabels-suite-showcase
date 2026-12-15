#include <stdio.h>
#include <string.h>
#include "cleanlayout.h"

static void on_layout_event(uint32_t event_code, const char* event_json, void* user_data) {
    int* counter = (int*)user_data;
    (*counter)++;
    printf("[C Event #%d | code=%u] %s\n", *counter, event_code, event_json);
}

int main(void) {
    const char* graph =
        "{\"schemaVersion\":\"1.0\",\"options\":{\"direction\":\"LR\",\"profile\":\"balanced\",\"edgeRoutingStyle\":\"roundedOrthogonal\"},"
        "\"nodes\":[{\"id\":\"a\",\"label\":\"Trigger\",\"width\":120,\"height\":70,\"ports\":[{\"id\":\"a.out\",\"side\":\"E\",\"offset\":{\"x\":120,\"y\":35}}]},"
        "{\"id\":\"b\",\"label\":\"Orchestrator\",\"width\":150,\"height\":90,\"ports\":[{\"id\":\"b.in\",\"side\":\"W\",\"offset\":{\"x\":0,\"y\":45}},{\"id\":\"b.out\",\"side\":\"E\",\"offset\":{\"x\":150,\"y\":45}}]},"
        "{\"id\":\"c\",\"label\":\"Verifier\",\"width\":120,\"height\":70,\"ports\":[{\"id\":\"c.in\",\"side\":\"W\",\"offset\":{\"x\":0,\"y\":35}}]}],"
        "\"edges\":[{\"id\":\"ab\",\"source\":{\"node\":\"a\",\"port\":\"a.out\"},\"target\":{\"node\":\"b\",\"port\":\"b.in\"}},"
        "{\"id\":\"bc\",\"source\":{\"node\":\"b\",\"port\":\"b.out\"},\"target\":{\"node\":\"c\",\"port\":\"c.in\"}}]}";

    printf("CleanLayout ABI v%s\n", cl_api_version());
    ClSession* sess = cl_session_create(graph);
    if (!sess) return 1;

    int event_count = 0;
    cl_session_set_event_callback(sess, on_layout_event, &event_count);

    /* Mutate live properties (fires CL_EVENT_PROPERTY_CHANGED + CL_EVENT_LAYOUT_COMMITTED) */
    cl_session_set_property(sess, "node", "a", "shape", "diamond");
    cl_session_set_property(sess, "node", "a", "badge", "START");
    cl_session_set_property(sess, "edge", "ab", "arrowEnd", "crowsFoot");
    cl_session_set_property(sess, "graph", "graph", "theme", "blueprint");

    char* shape = cl_session_get_property(sess, "node", "a", "shape");
    if (shape) { printf("Verified node 'a' shape = %s\n", shape); cl_free_string(shape); }

    /* Interactive move, hit-test, undo, redo & DOT export */
    cl_session_move_node(sess, "a", 40.0, 90.0);
    char* hit = cl_session_hit_test(sess, 80.0, 120.0, 6.0);
    if (hit) { printf("HitTest: %s\n", hit); cl_free_string(hit); }
    cl_session_undo(sess);
    cl_session_redo(sess);

    char* dot = cl_session_export_dot(sess);
    if (dot) { printf("Graphviz DOT: %zu bytes\n", strlen(dot)); cl_free_string(dot); }
    char* svg = cl_session_render_svg(sess);
    if (svg) { printf("Rendered SVG: %zu bytes (total C events: %d)\n", strlen(svg), event_count); cl_free_string(svg); }

    cl_session_destroy(sess);
    return 0;
}
