package main

import (
	"fmt"
	"os"
	"syscall"
	"unsafe"
)

func cstr(s string) uintptr {
	b := append([]byte(s), 0)
	return uintptr(unsafe.Pointer(&b[0]))
}

func readCstr(p uintptr) string {
	if p == 0 { return "" }
	var out []byte
	for i := uintptr(0); ; i++ {
		b := *(*byte)(unsafe.Pointer(p + i))
		if b == 0 { break }
		out = append(out, b)
	}
	return string(out)
}

func main() {
	dllPath := os.Args[1]
	dll := syscall.NewLazyDLL(dllPath)
	verPtr, _, _ := dll.NewProc("cleancharts_abi_version").Call()
	h, _, _ := dll.NewProc("cleancharts_chart_new").Call()
	events := 0
	cb := syscall.NewCallback(func(h, ev, payload, ud uintptr) uintptr { events++; return 0 })
	dll.NewProc("cleancharts_chart_set_event_callback").Call(h, cb, 0)
	dll.NewProc("cleancharts_chart_set_property").Call(h, cstr("title"), cstr("Quarterly ARR"))
	dll.NewProc("cleancharts_chart_add_series").Call(h, cstr("2026"), cstr("10,20,30"))
	dll.NewProc("cleancharts_chart_close").Call(h)
	if events < 1 { panic("expected >= 1 native event") }
	fmt.Printf("CleanCharts Go OO FFI PASS (version=%s, events=%d)\n", readCstr(verPtr), events)
}
