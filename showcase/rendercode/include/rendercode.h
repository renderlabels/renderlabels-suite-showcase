/* SPDX-License-Identifier: LicenseRef-RenderLabels-Proprietary
 * Copyright (c) 2026 Daniel Frede (inetconnector.com). All rights reserved.
 * RenderCode C / C++ ABI Header (Drop-in high-speed replacement for Zint).
 */
#ifndef RENDERCODE_H
#define RENDERCODE_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

typedef struct RenderCodeHandle RenderCodeHandle;

typedef struct {
    uint8_t  ec_level;     /* 0=Auto, 1=Low, 2=Medium, 3=Quartile, 4=High */
    int32_t  quiet_zone;   /* < 0 = ISO standard default */
    int32_t  bar_height;   /* <= 0 = ISO standard default */
    uint32_t row_height;   /* stacked row height multiplier (default 3) */
    uint32_t scale;        /* pixels/dots per module (default 4) */
    uint32_t target_dpi;   /* 203, 300, or 600 DPI */
    uint8_t  bearer_bars;  /* 0 or 1 */
    uint8_t  rectangular;  /* 0 or 1 (DataMatrix rectangular) */
    uint8_t  show_text;    /* 0 or 1 */
} RenderCodeOptions;

typedef struct {
    uint8_t* ptr;
    size_t   len;
    uint32_t width;
    uint32_t height;
    uint32_t stride;
    int32_t  status;       /* 0 = OK, < 0 = error */
} RenderCodeBuffer;

typedef struct {
    uint8_t grade_letter;  /* 'A'..'F' */
    float   grade_numeric; /* 0.0..4.0 */
    uint8_t quiet_zone_ok;
    float   x_dimension_mm;
    float   x_dimension_mils;
    float   symbol_width_mm;
    float   symbol_height_mm;
    float   dark_ratio;
} RenderCodeQuality;

/* Core Symbology IDs */
#define RENDERCODE_CODE128             100
#define RENDERCODE_GS1_128             101
#define RENDERCODE_EAN14               102
#define RENDERCODE_SSCC18              103
#define RENDERCODE_UPU_S10             104
#define RENDERCODE_EAN13               110
#define RENDERCODE_EAN8                111
#define RENDERCODE_UPCA                112
#define RENDERCODE_UPCE                113
#define RENDERCODE_CODE39              120
#define RENDERCODE_CODE93              123
#define RENDERCODE_PZN8                124
#define RENDERCODE_ITF                 130
#define RENDERCODE_ITF14               131
#define RENDERCODE_DP_LEITCODE         132
#define RENDERCODE_DP_IDENTCODE        133
#define RENDERCODE_CODABAR             140
#define RENDERCODE_DATABAR_OMNI        150
#define RENDERCODE_QR                  200
#define RENDERCODE_MICRO_QR            201
#define RENDERCODE_RMQR                202
#define RENDERCODE_GS1_QR              203
#define RENDERCODE_EPC_QR              204
#define RENDERCODE_SWISS_QR            205
#define RENDERCODE_DATAMATRIX          210
#define RENDERCODE_GS1_DATAMATRIX      211
#define RENDERCODE_AZTEC               220
#define RENDERCODE_AZTEC_RUNES         221
#define RENDERCODE_MAXICODE            230
#define RENDERCODE_DOTCODE             240
#define RENDERCODE_PDF417              300
#define RENDERCODE_PDF417_COMPACT      301
#define RENDERCODE_MICRO_PDF417        302
#define RENDERCODE_CODABLOCK_F         303
#define RENDERCODE_USPS_IMB            400
#define RENDERCODE_RM4SCC              410
#define RENDERCODE_KIX                 411
#define RENDERCODE_MAILMARK            412
#define RENDERCODE_AUSTRALIA_POST      420
#define RENDERCODE_JAPAN_POST          430

const char*       rendercode_version(void);
const char*       rendercode_last_error(void);
int32_t           rendercode_set_license_key(const char* key);
void              rendercode_clear_license_key(void);
RenderCodeBuffer  rendercode_license_status_json(void);
uint32_t          rendercode_symbology_count(void);
RenderCodeBuffer  rendercode_list_symbologies_json(void);

RenderCodeHandle* rendercode_encode(uint32_t symbology_id, const uint8_t* data_ptr, size_t data_len, const RenderCodeOptions* opts);
RenderCodeHandle* rendercode_encode_by_name(const char* symbology_name, const uint8_t* data_ptr, size_t data_len, const RenderCodeOptions* opts);
uint32_t        rendercode_symbol_width(const RenderCodeHandle* handle);
uint32_t        rendercode_symbol_height(const RenderCodeHandle* handle);

RenderCodeBuffer  rendercode_render_svg(const RenderCodeHandle* handle);
RenderCodeBuffer  rendercode_render_png(const RenderCodeHandle* handle);
RenderCodeBuffer  rendercode_render_grayscale(const RenderCodeHandle* handle);
RenderCodeBuffer  rendercode_render_1bit(const RenderCodeHandle* handle);
RenderCodeBuffer  rendercode_render_pdf(const RenderCodeHandle* handle, float module_pt);
RenderCodeBuffer  rendercode_render_eps(const RenderCodeHandle* handle, float module_pt);
RenderCodeBuffer  rendercode_render_zpl(const RenderCodeHandle* handle, uint32_t x_dots, uint32_t y_dots);
RenderCodeBuffer  rendercode_render_escpos(const RenderCodeHandle* handle);
int32_t         rendercode_audit_quality(const RenderCodeHandle* handle, RenderCodeQuality* out);
char*           rendercode_version_label(const RenderCodeHandle* handle);

void            rendercode_free_handle(RenderCodeHandle* handle);
void            rendercode_free_buffer(RenderCodeBuffer buf);
void            rendercode_free_string(char* s);

/* Stateful Session, Properties & 4 Native Events */
#define RC_EVT_BEFORE_ENCODE    1u
#define RC_EVT_AFTER_ENCODE     2u
#define RC_EVT_PROPERTY_CHANGED 3u
#define RC_EVT_QUALITY_AUDITED  4u

typedef int32_t (*RenderCodeEventCallback)(uint64_t handle, uint32_t event_type, const char* payload_json, void* user_data);

uint64_t         rendercode_session_new(void);
int32_t          rendercode_session_close(uint64_t handle);
int32_t          rendercode_session_set_event_callback(uint64_t handle, RenderCodeEventCallback cb, void* user_data);
int32_t          rendercode_session_set_property(uint64_t handle, const char* key, const char* value);
RenderCodeBuffer rendercode_session_render_svg(uint64_t handle);
RenderCodeBuffer rendercode_session_render_png(uint64_t handle);

#ifdef __cplusplus
}
#endif
#endif /* RENDERCODE_H */
