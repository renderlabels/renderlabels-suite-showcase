<?php
// CleanCrypto PHP 8 FFI OO Wrapper with Properties & Native Events
class CleanCryptoSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* cleancrypto_abi_version(void);
            uint64_t cleancrypto_session_new(void);
            int cleancrypto_session_close(uint64_t);
            int cleancrypto_session_set_property(uint64_t, const char*, const char*);
            int cleancrypto_session_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
            int cleancrypto_session_check_policy(uint64_t, const char*, const char*);
        ", $dllPath);
        $this->h = $this->ffi->cleancrypto_session_new();
        $this->ffi->cleancrypto_session_set_event_callback($this->h, function($h, $ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->cleancrypto_abi_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->cleancrypto_session_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('policy_profile', 'REGULATORY_BSI');
        $ok = $this->ffi->cleancrypto_session_check_policy($this->h, "MD5", "hash"); assert($ok <= 0);
    }
    public function close(): void {
        if ($this->h) { $this->ffi->cleancrypto_session_close($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\KI\\NomaMica\\CleanCrypto\\target\\release\\cleancrypto_ffi.dll';
    $sdk = new CleanCryptoSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "CleanCrypto PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
