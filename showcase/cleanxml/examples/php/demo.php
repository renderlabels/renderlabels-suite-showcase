<?php
declare(strict_types=1);
/**
 * CleanXML — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanxml_ffi.so';
if (!is_file($libPath)) {
    echo "CleanXML PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanxml_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleanxml_version(void);", $libPath);
echo "CleanXML Engine Version: " . FFI::string($ffi->cleanxml_version()) . "\n";
