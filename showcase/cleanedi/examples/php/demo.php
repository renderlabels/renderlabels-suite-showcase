<?php
declare(strict_types=1);
/**
 * CleanEDI — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanedi_ffi.so';
if (!is_file($libPath)) {
    echo "CleanEDI PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanedi_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleanedi_version(void);", $libPath);
echo "CleanEDI Engine Version: " . FFI::string($ffi->cleanedi_version()) . "\n";
