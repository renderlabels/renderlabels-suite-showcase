<?php
declare(strict_types=1);
/**
 * RenderCode — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './rendercode.so';
if (!is_file($libPath)) {
    echo "RenderCode PHP FFI Demo — Set RENDERLABELS_SDK_LIB to rendercode.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* rendercode_version(void);", $libPath);
echo "RenderCode Engine Version: " . FFI::string($ffi->rendercode_version()) . "\n";
