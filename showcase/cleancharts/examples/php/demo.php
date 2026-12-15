<?php
declare(strict_types=1);
/**
 * CleanCharts — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleancharts_ffi.so';
if (!is_file($libPath)) {
    echo "CleanCharts PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleancharts_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleancharts_abi_version(void);", $libPath);
echo "CleanCharts Engine Version: " . FFI::string($ffi->cleancharts_abi_version()) . "\n";
