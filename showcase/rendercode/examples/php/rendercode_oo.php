<?php
// RenderCode PHP 8 FFI OO Wrapper with Properties & Native Events
class RenderCodeSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* rendercode_version(void);
            uint64_t rendercode_session_new(void);
            int rendercode_session_close(uint64_t);
            int rendercode_session_set_property(uint64_t, const char*, const char*);
            int rendercode_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
            
        ", $dllPath);
        $this->h = $this->ffi->rendercode_session_new();
        $this->ffi->rendercode_session_set_event_callback($this->h, function($h, $ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->rendercode_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->rendercode_session_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('symbology', 'qr');
        $this->ffi->rendercode_session_set_property($this->h, "data", "https://renderlabels.com");
    }
    public function close(): void {
        if ($this->h) { $this->ffi->rendercode_session_close($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\Renderlabels\\rendercode\\target\\release\\rendercode.dll';
    $sdk = new RenderCodeSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "RenderCode PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
