#include <iostream>
#include <vector>
#include "cleancrypto.h"

int main() {
    std::vector<uint8_t> pk(CC_X25519_MLKEM768_PK_BYTES), sk(CC_X25519_MLKEM768_SK_BYTES);
    int rc = cleancrypto_x25519_mlkem768_keygen(pk.data(), pk.size(), sk.data(), sk.size());
    std::cout << "CleanCrypto C++ Hybrid X25519+ML-KEM-768 KeyGen rc=" << rc << " (pk=" << pk.size() << " B)\n";
    return 0;
}
