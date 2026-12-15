#include <jni.h>
#include <stdint.h>
#include <stdio.h>
#include <stddef.h>

extern const char* cleancrypto_abi_version(void);
extern uint64_t cleancrypto_session_new(void);
extern int cleancrypto_session_close(uint64_t);
extern int cleancrypto_session_set_property(uint64_t, const char*, const char*);
extern int cleancrypto_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
extern int cleancrypto_session_check_policy(uint64_t, const char*, const char*);

static int g_events = 0;
static int on_ev(uint64_t h, uint32_t ev, const char* p, void* u) { (void)h;(void)ev;(void)p;(void)u; g_events++; return 0; }

JNIEXPORT jstring JNICALL Java_CleanCryptoSdk_nativeSelfTest(JNIEnv* env, jclass cls) {
    (void)cls;
    g_events = 0;
    const char* ver = cleancrypto_abi_version();
    uint64_t h = cleancrypto_session_new();
    cleancrypto_session_set_event_callback(h, on_ev, NULL);
    cleancrypto_session_set_property(h, "policy_profile", "REGULATORY_BSI");
    cleancrypto_session_check_policy(h, "MD5", "hash");
    cleancrypto_session_close(h);
    char buf[256];
    snprintf(buf, sizeof(buf), "JAVA_OK ver=%s events=%d", ver ? ver : "?", g_events);
    return (*env)->NewStringUTF(env, buf);
}
