#include <stdio.h>
#include <string.h>
#include "cleancrypto.h"

int main(void) {
    printf("CleanCrypto PQC ABI v%s\n", cleancrypto_abi_version());
    uint8_t pk[CC_MLKEM768_PK_BYTES], sk[CC_MLKEM768_SK_BYTES], ct[CC_MLKEM768_CT_BYTES];
    uint8_t ss1[CC_MLKEM768_SS_BYTES], ss2[CC_MLKEM768_SS_BYTES];

    if (cleancrypto_mlkem768_keygen(pk, sizeof(pk), sk, sizeof(sk)) == CC_OK &&
        cleancrypto_mlkem768_encapsulate(pk, sizeof(pk), ct, sizeof(ct), ss1, sizeof(ss1)) == CC_OK &&
        cleancrypto_mlkem768_decapsulate(sk, sizeof(sk), ct, sizeof(ct), ss2, sizeof(ss2)) == CC_OK) {
        printf("FIPS 203 ML-KEM-768 Shared Secret Match: %s\n", memcmp(ss1, ss2, sizeof(ss1)) == 0 ? "PASS" : "FAIL");
    }

    uint8_t dsa_pk[CC_MLDSA65_PK_BYTES], dsa_sk[CC_MLDSA65_SK_BYTES], sig[CC_MLDSA65_SIG_BYTES];
    const uint8_t msg[] = "RenderLabels Post-Quantum Audit Payload";
    const uint8_t ctx[] = "renderlabels-v1";
    if (cleancrypto_mldsa65_keygen(dsa_pk, sizeof(dsa_pk), dsa_sk, sizeof(dsa_sk)) == CC_OK &&
        cleancrypto_mldsa65_sign(dsa_sk, sizeof(dsa_sk), msg, sizeof(msg) - 1, ctx, sizeof(ctx) - 1, sig, sizeof(sig)) == CC_OK) {
        int ok = cleancrypto_mldsa65_verify(dsa_pk, sizeof(dsa_pk), msg, sizeof(msg) - 1, ctx, sizeof(ctx) - 1, sig, sizeof(sig));
        printf("FIPS 204 ML-DSA-65 Verify: %s\n", ok == CC_OK ? "PASS" : "FAIL");
    }
    return 0;
}
