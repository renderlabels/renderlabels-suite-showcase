#pragma once

#include <stddef.h>
#include <stdint.h>
#include "../../src/zpl/capi.h"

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

/* --- Stateful ZPL Label Builder, Properties & 5 Native Events --- */
#define RL_ZPL_EVT_FIELD_ADDING     1u
#define RL_ZPL_EVT_FIELD_ADDED      2u
#define RL_ZPL_EVT_PROPERTY_CHANGED 3u
#define RL_ZPL_EVT_BEFORE_RENDER    4u
#define RL_ZPL_EVT_AFTER_RENDER     5u

typedef int (*RlZplEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

ZPL_RENDER_API uint64_t rl_zpl_builder_new(void);
ZPL_RENDER_API int rl_zpl_builder_close(uint64_t handle);
ZPL_RENDER_API int rl_zpl_builder_set_event_callback(uint64_t handle, RlZplEventCallback cb, void* user_data);
ZPL_RENDER_API int rl_zpl_builder_set_property(uint64_t handle, const char* key, const char* value);
ZPL_RENDER_API int rl_zpl_builder_add_text(uint64_t handle, uint32_t x, uint32_t y, uint32_t height, uint32_t width, const char* text);
ZPL_RENDER_API int rl_zpl_builder_add_box(uint64_t handle, uint32_t x, uint32_t y, uint32_t w, uint32_t h, uint32_t thickness);
ZPL_RENDER_API int rl_zpl_builder_add_barcode128(uint64_t handle, uint32_t x, uint32_t y, uint32_t height, const char* data);
ZPL_RENDER_API int rl_zpl_builder_add_qrcode(uint64_t handle, uint32_t x, uint32_t y, uint32_t mag, const char* data);
ZPL_RENDER_API int rl_zpl_builder_to_zpl(uint64_t handle, unsigned char** out_ptr, size_t* out_len);
ZPL_RENDER_API int rl_zpl_builder_render_png(uint64_t handle, unsigned char** out_ptr, size_t* out_len);

#ifdef __cplusplus
}
#endif
