<?php
declare(strict_types=1);
/**
 * CleanSlides — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './cleanslides_ffi.so';
if (!is_file($libPath)) {
    echo "CleanSlides PHP FFI Demo — Set RENDERLABELS_SDK_LIB to cleanslides_ffi.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* cleanslides_version(void);", $libPath);
echo "CleanSlides Engine Version: " . FFI::string($ffi->cleanslides_version()) . "\n";
