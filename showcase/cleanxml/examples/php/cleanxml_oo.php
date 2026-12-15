<?php
// CleanXml PHP 8 FFI OO Wrapper with Properties & Native Events
class CleanXmlSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* cleanxml_version(void);
            uint64_t cleanxml_session_new(void);
            int cleanxml_session_close(uint64_t);
            int cleanxml_session_set_property(uint64_t, const char*, const char*);
            int cleanxml_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
            char* cleanxml_session_load(uint64_t, const char*, size_t); void cleanxml_free_string(char*);
        ", $dllPath);
        $this->h = $this->ffi->cleanxml_session_new();
        $this->ffi->cleanxml_session_set_event_callback($this->h, function($h, $ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->cleanxml_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->cleanxml_session_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('max_depth', '64');
        $s = "<r><v>42</v></r>"; $p = $this->ffi->cleanxml_session_load($this->h, $s, strlen($s)); if ($p !== null) $this->ffi->cleanxml_free_string($p);
    }
    public function close(): void {
        if ($this->h) { $this->ffi->cleanxml_session_close($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\CleanXML\\target\\release\\cleanxml_ffi.dll';
    $sdk = new CleanXmlSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "CleanXml PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
