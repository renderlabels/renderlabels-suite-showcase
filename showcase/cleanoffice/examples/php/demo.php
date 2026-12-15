<?php
declare(strict_types=1);
/**
 * CleanOffice — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanoffice_ffi.so';
if (!is_file($libPath)) {
    echo "CleanOffice PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanoffice_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleanoffice_version(void);", $libPath);
echo "CleanOffice Engine Version: " . FFI::string($ffi->cleanoffice_version()) . "\n";
