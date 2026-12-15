<?php
// CleanPdf PHP 8 FFI OO Wrapper with Properties & Native Events
class CleanPdfSdk {
    public FFI $ffi;
    public $h;
    public int $events = 0;
    public function __construct(string $dllPath) {
        $this->ffi = FFI::cdef("
            const char* cleanpdf_version(void);
            void* cleanpdf_builder_new(void);
            void cleanpdf_builder_free(void*);
            int cleanpdf_builder_set_property(void*, const char*, const char*);
            int cleanpdf_builder_set_event_callback(void*, int (*cb)(uint32_t, const char*, void*), void*);
            int cleanpdf_builder_add_page(void*, double, double); int cleanpdf_builder_page_count(void*);
        ", $dllPath);
        $this->h = $this->ffi->cleanpdf_builder_new();
        $this->ffi->cleanpdf_builder_set_event_callback($this->h, function($ev, $ptr, $ud) { $this->events++; return 0; }, null);
    }
    public function version(): string { $v = $this->ffi->cleanpdf_version(); return is_string($v) ? $v : FFI::string($v); }
    public function setProperty(string $k, string $v): void {
        $this->ffi->cleanpdf_builder_set_property($this->h, $k, $v);
    }
    public function runDemo(): void {
        $this->setProperty('title', 'CleanPDF OO Demo');
        $this->ffi->cleanpdf_builder_add_page($this->h, 595.28, 841.89); $pages = $this->ffi->cleanpdf_builder_page_count($this->h); assert($pages === 1);
    }
    public function close(): void {
        if ($this->h) { $this->ffi->cleanpdf_builder_free($this->h); $this->h = null; }
    }
}
if (PHP_SAPI === 'cli' && realpath($argv[0] ?? '') === __FILE__) {
    $dll = $argv[1] ?? 'C:\\Users\\frede\\Projekte\\CleanPDF\\target\\release\\cleanpdf_ffi.dll';
    $sdk = new CleanPdfSdk($dll);
    $sdk->runDemo();
    assert($sdk->events >= 1, 'Expected native events');
    echo "CleanPdf PHP OO FFI PASS (version=" . $sdk->version() . ", events=" . $sdk->events . ")\n";
    $sdk->close();
}
