#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cleaninvoice_version(void);
extern uint64_t cleaninvoice_builder_new(void);
extern int cleaninvoice_builder_close(uint64_t);
extern int cleaninvoice_builder_set_property(uint64_t, const char*, const char*);
extern int cleaninvoice_builder_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
extern int cleaninvoice_builder_add_line(uint64_t, const char*, double, double, double);

static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_CleanInvoiceSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cleaninvoice_version();
    uint64_t h = cleaninvoice_builder_new();
    cleaninvoice_builder_set_event_callback(h, on_ev, NULL);
    cleaninvoice_builder_set_property(h, "invoice_number", "INV-2026-100");
    cleaninvoice_builder_add_line(h, "License", 2.0, 499.0, 19.0);
    cleaninvoice_builder_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
