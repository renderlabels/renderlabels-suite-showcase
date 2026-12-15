<?php
// CleanInvoice PHP 8 FFI OO Wrapper with Properties & Native Events
class CleanInvoiceSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* cleaninvoice_version(void);
            uint64_t cleaninvoice_builder_new(void);
            int cleaninvoice_builder_close(uint64_t);
            int cleaninvoice_builder_set_property(uint64_t, const char*, const char*);
            int cleaninvoice_builder_set_event_callback(uint64_t, int (*cb)(uint64_t, uint32_t, const char*, void*), void*);
            int cleaninvoice_builder_add_line(uint64_t, const char*, double, double, double);
        ", $dllPath);
        $this->h = $this->ffi->cleaninvoice_builder_new();
        $this->ffi->cleaninvoice_builder_set_event_callback($this->h, function($h, $ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->cleaninvoice_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->cleaninvoice_builder_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('invoice_number', 'INV-2026-100');
        $this->ffi->cleaninvoice_builder_add_line($this->h, "License", 2.0, 499.0, 19.0);
    }
    public function close(): void {
        if ($this->h) { $this->ffi->cleaninvoice_builder_close($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\CleanInvoice\\target\\release\\cleaninvoice_ffi.dll';
    $sdk = new CleanInvoiceSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "CleanInvoice PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
