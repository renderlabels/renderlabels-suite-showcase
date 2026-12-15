#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cleanpdf_version(void);
extern void* cleanpdf_builder_new(void);
extern void cleanpdf_builder_free(void*);
extern int cleanpdf_builder_set_property(void*, const char*, const char*);
extern int cleanpdf_builder_set_event_callback(void*, int (*cb)(uint32_t, const char*, void*), void*);
extern int cleanpdf_builder_add_page(void*, double, double); extern int cleanpdf_builder_page_count(void*);

static int g_events = 0;
static int on_ev(uint32_t ev, const char* p, void* u) { (void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_CleanPdfSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cleanpdf_version();
    void* h = cleanpdf_builder_new();
    cleanpdf_builder_set_event_callback(h, on_ev, NULL);
    cleanpdf_builder_set_property(h, "title", "CleanPDF OO Demo");
    cleanpdf_builder_add_page(h, 595.28, 841.89);
    cleanpdf_builder_free(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
