<?php
declare(strict_types=1);
/**
 * CleanCrypto — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleancrypto_ffi.so';
if (!is_file($libPath)) {
    echo "CleanCrypto PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleancrypto_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleancrypto_abi_version(void);", $libPath);
echo "CleanCrypto Engine Version: " . FFI::string($ffi->cleancrypto_abi_version()) . "\n";
