#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cleanedi_version(void);
extern uint64_t cleanedi_session_new(void);
extern int cleanedi_session_close(uint64_t);
extern int cleanedi_session_set_property(uint64_t, const char*, const char*);
extern int cleanedi_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
extern int cleanedi_session_add_segment(uint64_t, const char*);

static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_CleanEdiSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cleanedi_version();
    uint64_t h = cleanedi_session_new();
    cleanedi_session_set_event_callback(h, on_ev, NULL);
    cleanedi_session_set_property(h, "sender_id", "SENDER01");
    cleanedi_session_add_segment(h, "BGM+380+INV-2026+9");
    cleanedi_session_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
