#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* rendercode_version(void);
extern uint64_t rendercode_session_new(void);
extern int rendercode_session_close(uint64_t);
extern int rendercode_session_set_property(uint64_t, const char*, const char*);
extern int rendercode_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);


static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_RenderCodeSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = rendercode_version();
    uint64_t h = rendercode_session_new();
    rendercode_session_set_event_callback(h, on_ev, NULL);
    rendercode_session_set_property(h, "symbology", "qr");
    rendercode_session_set_property(h, "data", "https://renderlabels.com");
    rendercode_session_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
