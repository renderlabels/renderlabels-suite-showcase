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
	verPtr, _, _ := dll.NewProc("cleancrypto_abi_version").Call()
	h, _, _ := dll.NewProc("cleancrypto_session_new").Call()
	events := 0
	cb := syscall.NewCallback(func(h, ev, payload, ud uintptr) uintptr { events++; return 0 })
	dll.NewProc("cleancrypto_session_set_event_callback").Call(h, cb, 0)
	dll.NewProc("cleancrypto_session_set_property").Call(h, cstr("policy_profile"), cstr("REGULATORY_BSI"))
	dll.NewProc("cleancrypto_session_check_policy").Call(h, cstr("MD5"), cstr("hash"))
	dll.NewProc("cleancrypto_session_close").Call(h)
	if events < 1 { panic("expected >= 1 native event") }
	fmt.Printf("CleanCrypto Go OO FFI PASS (version=%s, events=%d)\n", readCstr(verPtr), events)
}
