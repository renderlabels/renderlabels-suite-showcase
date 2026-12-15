<?php
declare(strict_types=1);
/**
 * CleanLayout — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanlayout_ffi.so';
if (!is_file($libPath)) {
    echo "CleanLayout PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanlayout_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cl_api_version(void);", $libPath);
echo "CleanLayout Engine Version: " . FFI::string($ffi->cl_api_version()) . "\n";
