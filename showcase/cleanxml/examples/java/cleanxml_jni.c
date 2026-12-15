#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cleanxml_version(void);
extern uint64_t cleanxml_session_new(void);
extern int cleanxml_session_close(uint64_t);
extern int cleanxml_session_set_property(uint64_t, const char*, const char*);
extern int cleanxml_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
extern char* cleanxml_session_load(uint64_t, const char*, size_t); extern void cleanxml_free_string(char*);

static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_CleanXmlSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cleanxml_version();
    uint64_t h = cleanxml_session_new();
    cleanxml_session_set_event_callback(h, on_ev, NULL);
    cleanxml_session_set_property(h, "max_depth", "64");
    char* r = cleanxml_session_load(h, "<r><v>42</v></r>", 15); if (r) cleanxml_free_string(r);
    cleanxml_session_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
