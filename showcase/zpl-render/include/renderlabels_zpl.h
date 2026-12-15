#pragma once

#include <stddef.h>
#include <stdint.h>
#ifndef ZPL_RENDER_API
#define ZPL_RENDER_API
#endif

#ifdef __cplusplus
extern "C" {
#endif

/** Returns engine version ("2.0.0"). */
ZPL_RENDER_API const char* rl_zpl_version(void);

/** Returns JSON engine capabilities (CleanPDF PDF 2.0, RenderCode barcodes, no unsafe core). */
ZPL_RENDER_API const char* rl_zpl_capabilities_json(void);

/** Renders ZPL II to PNG bytes. Caller frees *out_ptr via rl_zpl_free_bytes(*out_ptr, *out_len). Returns 0 on success. */
ZPL_RENDER_API int rl_zpl_render_png(const char* zpl_utf8, uint32_t source_dpi, uint32_t target_dpi, uint32_t width, uint32_t height, unsigned char** out_ptr, size_t* out_len);

/** Renders ZPL II to sanitized vector/hybrid SVG bytes. Caller frees via rl_zpl_free_bytes. Returns 0 on success. */
ZPL_RENDER_API int rl_zpl_render_svg(const char* zpl_utf8, uint32_t source_dpi, uint32_t target_dpi, uint32_t width, uint32_t height, unsigned char** out_ptr, size_t* out_len);

/** Renders ZPL II to ISO 32000-2 PDF bytes via CleanPDF. Caller frees via rl_zpl_free_bytes. Returns 0 on success. */
ZPL_RENDER_API int rl_zpl_render_pdf(const char* zpl_utf8, uint32_t source_dpi, uint32_t target_dpi, uint32_t width, uint32_t height, unsigned char** out_ptr, size_t* out_len);

/** Frees buffers returned by rl_zpl_render_* or rl_zpl_license_status_json. */
ZPL_RENDER_API void rl_zpl_free_bytes(unsigned char* ptr, size_t len);

/** Activates offline ZPLSDK1.0-1 Ed25519 license key. Returns 0 if valid. */
ZPL_RENDER_API int rl_zpl_license_set(const char* key_utf8);

/** Returns active offline license status JSON. Caller frees via rl_zpl_free_bytes. */
ZPL_RENDER_API int rl_zpl_license_status_json(unsigned char** out_ptr, size_t* out_len);

#ifdef __cplusplus
}
#endif
