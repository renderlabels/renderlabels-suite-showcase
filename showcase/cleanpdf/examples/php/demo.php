<?php
declare(strict_types=1);
/**
 * CleanPDF — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanpdf_ffi.so';
if (!is_file($libPath)) {
    echo "CleanPDF PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanpdf_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleanpdf_version(void);", $libPath);
echo "CleanPDF Engine Version: " . FFI::string($ffi->cleanpdf_version()) . "\n";
