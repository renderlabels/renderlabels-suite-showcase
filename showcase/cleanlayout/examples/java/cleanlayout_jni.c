#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cl_api_version(void);
extern void* cl_session_create(const char*);
extern void cl_session_destroy(void*);

extern int cl_session_set_event_callback(void*, void (*cb)(uint32_t, const char*, void*), void*);
extern int cl_session_move_node(void*, const char*, double, double); extern uint64_t cl_session_revision(void*);

static int g_events = 0;
static void on_ev(uint32_t ev, const char* p, void* u) { (void)ev;(void)p;(void)u; g_events++; }

JNIEXPORT jstring JNICALL Java_CleanLayoutSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cl_api_version();
    void* h = cl_session_create("{\"algorithm\":\"hierarchical\",\"nodes\":[{\"id\":\"a\",\"label\":\"A\",\"width\":80,\"height\":40}],\"edges\":[]}");
    cl_session_set_event_callback(h, on_ev, NULL);
    
    cl_session_move_node(h, "a", 120.0, 80.0);
    cl_session_destroy(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
