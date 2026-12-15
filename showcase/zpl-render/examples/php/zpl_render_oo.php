<?php
// ZplRender PHP 8 FFI OO Wrapper with Properties & Native Events
class ZplRenderSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* rl_zpl_version(void);
            uint64_t rl_zpl_builder_new(void);
            int rl_zpl_builder_close(uint64_t);
            int rl_zpl_builder_set_property(uint64_t, const char*, const char*);
            int rl_zpl_builder_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
            int rl_zpl_builder_add_text(uint64_t, uint32_t, uint32_t, uint32_t, uint32_t, const char*);
        ", $dllPath);
        $this->h = $this->ffi->rl_zpl_builder_new();
        $this->ffi->rl_zpl_builder_set_event_callback($this->h, function($h, $ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->rl_zpl_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->rl_zpl_builder_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('dpi', '203');
        $this->ffi->rl_zpl_builder_add_text($this->h, 40, 40, 32, 32, "ZPL OO Demo");
    }
    public function close(): void {
        if ($this->h) { $this->ffi->rl_zpl_builder_close($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\ZPL-Render\\native-rust\\target\\release\\zpl_render.dll';
    $sdk = new ZplRenderSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "ZplRender PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
