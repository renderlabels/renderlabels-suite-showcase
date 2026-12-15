<?php
declare(strict_types=1);
/**
 * RenderLabels ZPL 2.0 — PHP 8.x FFI Integration Example (Zero Composer Dependencies).
 */
$libPath = getenv('RENDERLABELS_SDK_LIB') ?: './ZPL-Render.so';
if (!is_file($libPath)) {
    echo "RenderLabels ZPL 2.0 PHP FFI Demo — Set RENDERLABELS_SDK_LIB to ZPL-Render.dll/.so\n";
    exit(0);
}
$ffi = FFI::cdef("const char* rl_zpl_version(void);", $libPath);
echo "RenderLabels ZPL 2.0 Engine Version: " . FFI::string($ffi->rl_zpl_version()) . "\n";
