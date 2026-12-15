<?php
declare(strict_types=1);

final class CleanSheetWorkbook
{
    private FFI $ffi;
    private int $handle;
    /** @var array<int, callable> */
    private array $listeners = [];
    /** @var mixed */
    private $cbRef = null;

    public const EVT_CELL_CHANGING = 1;
    public const EVT_CELL_CHANGED = 2;
    public const EVT_AFTER_RECALC = 8;
    public const EVT_AFTER_SAVE = 10;

    public function __construct(string $libPath)
    {
        $this->ffi = FFI::cdef("
            typedef struct { uint8_t* ptr; size_t len; } CsBytes;
            typedef int (*CsEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);
            char* cleansheet_version(void);
            void cleansheet_free_str(char* ptr);
            void cleansheet_free_bytes(CsBytes buf);
            uint64_t cleansheet_wb_new(void);
            int cleansheet_wb_close(uint64_t handle);
            int cleansheet_wb_set_event_callback(uint64_t handle, CsEventCallback cb, void* user_data);
            int cleansheet_wb_clear_event_callback(uint64_t handle);
            char* cleansheet_wb_get_property(uint64_t handle, const char* key);
            int cleansheet_wb_set_property(uint64_t handle, const char* key, const char* value);
            int cleansheet_wb_set_cell(uint64_t handle, uint32_t sheet_idx, const char* a1, const char* val_or_formula);
            char* cleansheet_wb_get_cell(uint64_t handle, uint32_t sheet_idx, const char* a1);
            int cleansheet_wb_set_cell_style_json(uint64_t handle, uint32_t sheet_idx, const char* range_a1, const char* style_json);
            int cleansheet_wb_recalc(uint64_t handle);
            int cleansheet_wb_save(uint64_t handle, const char* format_name, CsBytes* out);
        ", $libPath);
        $this->handle = $this->ffi->cleansheet_wb_new();
        $this->cbRef = function (int $h, int $eventType, $payloadPtr, $userData): int {
            if (!isset($this->listeners[$eventType])) return 0;
            $raw = is_string($payloadPtr) ? $payloadPtr : ($payloadPtr !== null ? FFI::string($payloadPtr) : '{}');
            $payload = json_decode($raw, true);
            $res = ($this->listeners[$eventType])($payload ?? []);
            return $res === false ? 1 : 0;
        };
        $this->ffi->cleansheet_wb_set_event_callback($this->handle, $this->cbRef, null);
    }

    public function version(): string
    {
        $p = $this->ffi->cleansheet_version();
        $s = FFI::string($p);
        $this->ffi->cleansheet_free_str($p);
        return $s;
    }

    public function on(int $eventType, callable $handler): void
    {
        $this->listeners[$eventType] = $handler;
    }

    public function setProperty(string $key, string $val): void
    {
        $this->ffi->cleansheet_wb_set_property($this->handle, $key, $val);
    }

    public function getProperty(string $key): string
    {
        $p = $this->ffi->cleansheet_wb_get_property($this->handle, $key);
        $s = FFI::string($p);
        $this->ffi->cleansheet_free_str($p);
        return $s;
    }

    public function setCell(int $sheet, string $a1, string $val): int
    {
        return $this->ffi->cleansheet_wb_set_cell($this->handle, $sheet, $a1, $val);
    }

    public function getCell(int $sheet, string $a1): string
    {
        $p = $this->ffi->cleansheet_wb_get_cell($this->handle, $sheet, $a1);
        $s = FFI::string($p);
        $this->ffi->cleansheet_free_str($p);
        return $s;
    }

    public function setStyle(int $sheet, string $rangeA1, array $style): void
    {
        $this->ffi->cleansheet_wb_set_cell_style_json($this->handle, $sheet, $rangeA1, json_encode($style));
    }

    public function recalc(): void { $this->ffi->cleansheet_wb_recalc($this->handle); }

    public function saveLength(string $format = "xlsx"): int
    {
        $out = $this->ffi->new("CsBytes");
        $rc = $this->ffi->cleansheet_wb_save($this->handle, $format, FFI::addr($out));
        if ($rc !== 0) throw new RuntimeException("Save failed rc=$rc");
        $len = (int)$out->len;
        $this->ffi->cleansheet_free_bytes($out);
        return $len;
    }

    public function close(): void
    {
        if ($this->handle !== 0) {
            $this->ffi->cleansheet_wb_clear_event_callback($this->handle);
            $this->ffi->cleansheet_wb_close($this->handle);
            $this->handle = 0;
        }
    }
}

$libPath = $argv[1] ?? (__DIR__ . '/../../target/release/' . (PHP_OS_FAMILY === 'Windows' ? 'cleansheet_ffi.dll' : 'libcleansheet_ffi.so'));
if (!extension_loaded('ffi')) {
    fwrite(STDERR, "PHP FFI extension not enabled.\n");
    exit(2);
}

$wb = new CleanSheetWorkbook($libPath);
$ver = $wb->version();
if ($ver !== '1.0.0') exit(1);

$events = 0;
$wb->on(CleanSheetWorkbook::EVT_CELL_CHANGING, function (array $e) use (&$events) {
    $events++;
    return ($e['a1'] ?? '') === 'Z99' ? false : true;
});
$wb->on(CleanSheetWorkbook::EVT_CELL_CHANGED, function (array $e) use (&$events) { $events++; });

$wb->setProperty("title", "PHP OO Report");
if ($wb->getProperty("title") !== "PHP OO Report") exit(4);

$wb->setCell(0, "B1", "21");
$wb->setCell(0, "B2", "=B1*2");
$wb->setStyle(0, "B2", ["bold" => true, "number_format" => "#,##0.00"]);
$wb->setCell(0, "Z99", "BLOCKED");
if ($wb->getCell(0, "Z99") !== "") exit(5);

$wb->recalc();
$b2 = $wb->getCell(0, "B2");
if ($b2 !== '42') exit(2);

$len = $wb->saveLength("xlsx");
if ($len < 100) exit(3);
$wb->close();
echo "PHP OO FFI PASS (version=$ver, B2=$b2, events=$events, xlsx={$len}B)\n";
