#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* rl_zpl_version(void);
extern uint64_t rl_zpl_builder_new(void);
extern int rl_zpl_builder_close(uint64_t);
extern int rl_zpl_builder_set_property(uint64_t, const char*, const char*);
extern int rl_zpl_builder_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
extern int rl_zpl_builder_add_text(uint64_t, uint32_t, uint32_t, uint32_t, uint32_t, const char*);

static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_ZplRenderSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = rl_zpl_version();
    uint64_t h = rl_zpl_builder_new();
    rl_zpl_builder_set_event_callback(h, on_ev, NULL);
    rl_zpl_builder_set_property(h, "dpi", "203");
    rl_zpl_builder_add_text(h, 40, 40, 32, 32, "ZPL OO Demo");
    rl_zpl_builder_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
