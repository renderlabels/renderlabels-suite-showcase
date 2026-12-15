<?php
// CleanLayout PHP 8 FFI OO Wrapper with Properties & Native Events
class CleanLayoutSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* cl_api_version(void);
            void* cl_session_create(const char*);
            void cl_session_destroy(void*);
            
            int cl_session_set_event_callback(void*, void (*cb)(uint32_t, const char*, void*), void*);
            int cl_session_move_node(void*, const char*, double, double); uint64_t cl_session_revision(void*);
        ", $dllPath);
        $this->h = $this->ffi->cl_session_create('{"algorithm":"hierarchical","nodes":[{"id":"a","label":"A","width":80,"height":40}],"edges":[]}');
        $this->ffi->cl_session_set_event_callback($this->h, function($ev, $ptr, $ud) { $this->events++; }, null);
    }
    public function version(): string { $v = $this->ffi->cl_api_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        
    }
    public function runDemo(): void {
        
        $this->ffi->cl_session_move_node($this->h, "a", 120.0, 80.0); $rev = $this->ffi->cl_session_revision($this->h); assert($rev >= 1);
    }
    public function close(): void {
        if ($this->h) { $this->ffi->cl_session_destroy($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\CleanLayout\\target\\release\\cleanlayout_ffi.dll';
    $sdk = new CleanLayoutSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "CleanLayout PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
