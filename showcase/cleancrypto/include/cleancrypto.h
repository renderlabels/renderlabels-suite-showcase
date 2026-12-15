/*
 * CleanCrypto C ABI Header — Version 1.0.0
 * Universal Post-Quantum Cryptography, Crypto-Agility & Security Validation Engine
 * License: MIT OR Apache-2.0
 */
#ifndef CLEANCRYPTO_H
#define CLEANCRYPTO_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

#define CC_OK                       0
#define CC_ERR_INVALID_ARG         -1
#define CC_ERR_BUFFER_TOO_SMALL    -2
#define CC_ERR_CRYPTO_FAILED       -3
#define CC_ERR_POLICY_UNSUPPORTED  -4
#define CC_ERR_PANIC              -99

#define CC_MLKEM768_PK_BYTES     1184
#define CC_MLKEM768_SK_BYTES     2400
#define CC_MLKEM768_CT_BYTES     1088
#define CC_MLKEM768_SS_BYTES       32

#define CC_MLDSA65_PK_BYTES      1952
#define CC_MLDSA65_SK_BYTES      4032
#define CC_MLDSA65_SIG_BYTES     3309

#define CC_X25519_MLKEM768_PK_BYTES 1216
#define CC_X25519_MLKEM768_SK_BYTES 2432
#define CC_SHA256_BYTES               32

const char* cleancrypto_abi_version(void);

int cleancrypto_policy_check(
    const char* profile_name,
    const char* algorithm_name,
    const char* operation_name
);

int cleancrypto_mlkem768_keygen(
    uint8_t* pk_out, size_t pk_len,
    uint8_t* sk_out, size_t sk_len
);

int cleancrypto_mlkem768_encapsulate(
    const uint8_t* pk, size_t pk_len,
    uint8_t* ct_out, size_t ct_len,
    uint8_t* ss_out, size_t ss_len
);

int cleancrypto_mlkem768_decapsulate(
    const uint8_t* sk, size_t sk_len,
    const uint8_t* ct, size_t ct_len,
    uint8_t* ss_out, size_t ss_len
);

int cleancrypto_mldsa65_keygen(
    uint8_t* pk_out, size_t pk_len,
    uint8_t* sk_out, size_t sk_len
);

int cleancrypto_mldsa65_sign(
    const uint8_t* sk, size_t sk_len,
    const uint8_t* msg, size_t msg_len,
    const uint8_t* ctx, size_t ctx_len,
    uint8_t* sig_out, size_t sig_len
);

int cleancrypto_mldsa65_verify(
    const uint8_t* pk, size_t pk_len,
    const uint8_t* msg, size_t msg_len,
    const uint8_t* ctx, size_t ctx_len,
    const uint8_t* sig, size_t sig_len
);

char* cleancrypto_provider_capabilities_json(void);
void  cleancrypto_free_string(char* ptr);

int cleancrypto_x25519_mlkem768_keygen(
    uint8_t* pk_out, size_t pk_len,
    uint8_t* sk_out, size_t sk_len
);

int cleancrypto_sha256(
    const uint8_t* data, size_t data_len,
    uint8_t* out, size_t out_len
);

/* Stateful CleanCrypto Session, Policy Properties & 4 Native Events */
#define CCR_EVT_POLICY_VIOLATION 1u
#define CCR_EVT_PROPERTY_CHANGED 2u
#define CCR_EVT_KEY_GENERATED    3u
#define CCR_EVT_AUDIT_LOG        4u

typedef int (*CleanCryptoEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

uint64_t cleancrypto_session_new(void);
int      cleancrypto_session_close(uint64_t handle);
int      cleancrypto_session_set_event_callback(uint64_t handle, CleanCryptoEventCallback cb, void* user_data);
int      cleancrypto_session_set_property(uint64_t handle, const char* key, const char* value);
int      cleancrypto_session_check_policy(uint64_t handle, const char* algorithm_name, const char* operation_name);

#ifdef __cplusplus
}
#endif

#endif /* CLEANCRYPTO_H */
