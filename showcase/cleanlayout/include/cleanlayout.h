#ifndef CLEANLAYOUT_H
#define CLEANLAYOUT_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

/** Opaque stateful layout session handle (thread-confined; free with cl_session_destroy). */
typedef struct ClSession ClSession;

/** Event codes delivered to ClEventCallback and cl_session_drain_events_json(). */
#define CL_EVENT_LAYOUT_STARTED        1u
#define CL_EVENT_PHASE_PROGRESS        2u
#define CL_EVENT_NODE_MOVED            3u
#define CL_EVENT_EDGE_ROUTED           4u
#define CL_EVENT_VALIDATION_COMPLETED  5u
#define CL_EVENT_LAYOUT_COMMITTED      6u
#define CL_EVENT_PROPERTY_CHANGED      7u
#define CL_EVENT_HIT_TEST              8u
#define CL_EVENT_SELECTION_CHANGED     9u
#define CL_EVENT_UNDO_REDO            10u
#define CL_EVENT_ERROR                11u

/** Host C callback invoked synchronously whenever the session emits a lifecycle or interaction event. */
typedef void (*ClEventCallback)(uint32_t event_code, const char* event_json, void* user_data);

/* --- One-Shot Stateless API --- */
const char* cl_api_version(void);
char* cl_layout_json(const char* graph_json);
char* cl_layout_svg(const char* graph_json);
char* cl_route_only_json(const char* graph_json);
char* cl_validate_json(const char* graph_json);
char* cl_explain_json(const char* graph_json);
int   cl_set_license_key(const char* key);
char* cl_license_status_json(void);
void  cl_free_string(char* ptr);

/* --- Stateful Interactive Session, Properties, Hit-Testing, Undo/Redo & Events API --- */
ClSession* cl_session_create(const char* graph_json);
void       cl_session_destroy(ClSession* session);
int        cl_session_set_event_callback(ClSession* session, ClEventCallback callback, void* user_data);
int        cl_session_set_property(ClSession* session, const char* target_type, const char* target_id, const char* key, const char* value);
char*      cl_session_get_property(const ClSession* session, const char* target_type, const char* target_id, const char* key);
int        cl_session_move_node(ClSession* session, const char* node_id, double x, double y);
int        cl_session_undo(ClSession* session);
int        cl_session_redo(ClSession* session);
uint64_t   cl_session_revision(const ClSession* session);
char*      cl_session_hit_test(ClSession* session, double x, double y, double tolerance);
char*      cl_session_layout_json(const ClSession* session);
char*      cl_session_render_svg(const ClSession* session);
char*      cl_session_export_graphml(const ClSession* session);
char*      cl_session_export_dot(const ClSession* session);
char*      cl_session_drain_events_json(ClSession* session);

#ifdef __cplusplus
}
#endif

#endif /* CLEANLAYOUT_H */
