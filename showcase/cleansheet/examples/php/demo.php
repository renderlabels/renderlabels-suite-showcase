<?php
declare(strict_types=1);
/**
 * CleanSheet — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleansheet_ffi.so';
if (!is_file($libPath)) {
    echo "CleanSheet PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleansheet_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleansheet_version(void);", $libPath);
echo "CleanSheet Engine Version: " . FFI::string($ffi->cleansheet_version()) . "\n";
