<?php
declare(strict_types=1);
/**
 * CleanInvoice — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleaninvoice_ffi.so';
if (!is_file($libPath)) {
    echo "CleanInvoice PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleaninvoice_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleaninvoice_version(void);", $libPath);
echo "CleanInvoice Engine Version: " . FFI::string($ffi->cleaninvoice_version()) . "\n";
